using GenbaseGoldReports.Application.Common.Exceptions;
using GenbaseGoldReports.Application.Common.Interfaces;
using GenbaseGoldReports.Domain.Entities.Accounting;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace GenbaseGoldReports.Application.Features.Accounting.Commands.UpdateCurrencyPayment
{
    public class UpdateCurrencyPaymentCommandHandler : IRequestHandler<UpdateCurrencyPaymentCommand, int>
    {
        private readonly IApplicationDbContext _context;
        private readonly ILedgerPostingService _ledgerPostingService;

        public UpdateCurrencyPaymentCommandHandler(
            IApplicationDbContext context,
            ILedgerPostingService ledgerPostingService)
        {
            _context = context;
            _ledgerPostingService = ledgerPostingService;
        }

        public async Task<int> Handle(UpdateCurrencyPaymentCommand request, CancellationToken cancellationToken)
        {
            var strategy = _context.Database.CreateExecutionStrategy();

            return await strategy.ExecuteAsync(async () =>
            {
                await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

                string divcode = string.IsNullOrWhiteSpace(request.Divcode) ? "DV01" : request.Divcode;

                var cpy = await _context.Cpys
                    .Include(x => x.Details)
                    .FirstOrDefaultAsync(x =>
                        x.Brncode == request.Brncode &&
                        x.Divcode == divcode &&
                        x.Doctype == "CPY" &&
                        x.Docno == request.Docno,
                        cancellationToken);

                if (cpy == null)
                {
                    throw new NotFoundException(nameof(Cpy), $"CPY-{request.Docno}");
                }

                decimal totalNetLc = request.Lines.Sum(l => l.Lcamount);
                decimal totalTax = request.Lines.Sum(l => l.Taxamt);
                decimal grandTotalLc = totalNetLc + totalTax;
                decimal rate = request.Currrate > 0m ? request.Currrate : 1m;
                decimal totalNetFc = Math.Round(totalNetLc / rate, 4);
                string nowTime = DateTime.UtcNow.ToString("HH:mm:ss");
                DateTime now = DateTime.UtcNow;

                cpy.Partycode = request.Partycode;
                cpy.Partyname = request.Partyname;
                cpy.Currcode = request.Currcode;
                cpy.Fccurr = request.Currcode;
                cpy.Currrate = rate;
                cpy.Docdate = request.Docdate.Date;
                cpy.Totnetamtfc = totalNetFc;
                cpy.Totnetamtbc = totalNetLc;
                cpy.Totalamt = totalNetLc;
                cpy.Taxamt = totalTax;
                cpy.Totalplustaxamt = grandTotalLc;
                cpy.Gtotnetamtfc = totalNetFc;
                cpy.Taxamt2 = totalTax;
                cpy.Gtotnetamtbc = grandTotalLc;
                cpy.Hnarration = request.Hnarration;
                cpy.Reference = string.IsNullOrWhiteSpace(request.Reference) ? "0" : request.Reference;
                cpy.Stimestamp = nowTime;
                cpy.Timestamp = now;
                cpy.Usercode = string.IsNullOrWhiteSpace(request.Usercode) ? "0" : request.Usercode;

                cpy.Details.Clear();

                int lineIndex = 1;
                foreach (var l in request.Lines)
                {
                    decimal lRate = l.Currrate > 0m ? l.Currrate : rate;
                    decimal fcAmt = l.Fcamount > 0m ? l.Fcamount : Math.Round(l.Lcamount / lRate, 2);

                    cpy.Details.Add(new Cpydet
                    {
                        Brncode = cpy.Brncode,
                        Divcode = cpy.Divcode,
                        Mdoctype = cpy.Mdoctype,
                        Sdoctype = cpy.Sdoctype,
                        Doctype = cpy.Doctype,
                        Docno = cpy.Docno,
                        Slno = lineIndex++,
                        Gord = "0",
                        Accode = l.Accode,
                        Totalamt = l.Lcamount,
                        Discamt = 0m,
                        Totalnetamt = 0m,
                        Pcs = 0,
                        Grqty = 0m,
                        Totalrate = 0m,
                        Docdate = cpy.Docdate,
                        Nfactor = 0,
                        Partycode = cpy.Partycode,
                        Ddchno = string.IsNullOrWhiteSpace(l.Ddchno) ? "0" : l.Ddchno,
                        Ddchbank = string.IsNullOrWhiteSpace(l.Ddchbank) ? "0" : l.Ddchbank,
                        Lcamount = l.Lcamount,
                        Fcamount = fcAmt,
                        Uniqueid = 1m,
                        Curraccode = "0",
                        Currsohcode = "0",
                        Currcohcode = "0",
                        Currrate = lRate,
                        Allocamt = 0m,
                        Jobcode = "0",
                        Jobamount = 0m,
                        Curr = l.Currcode,
                        Drcr = "Dr",
                        Acnat = "1",
                        Brnaccode = l.Accode,
                        Lnarration = l.Lnarration,
                        Macnat = "0",
                        Puqty = 0m,
                        Paymode = string.IsNullOrWhiteSpace(l.Paymode) ? "Cash" : l.Paymode,
                        Ddchdate = l.Ddchdate ?? now,
                        Currcode = l.Currcode,
                        Amountlc = 0m,
                        Fccurr = l.Currcode,
                        Exdiff = 0m,
                        Fixrate = 0m,
                        Taxamt = l.Taxamt,
                        Depbank = "0",
                        Isposted = 0,
                        Mkgamtrec = 0m,
                        Taxamtrec = 0m,
                        Otheramtrec = 0m,
                        Partytrn = "0",
                        Trnno = "0",
                        Currfc = l.Currcode,
                        Brnfrom = cpy.Brncode,
                        Cctype = "0",
                        Cccode = "0",
                        Taxrate = l.Taxrate,
                        Lctotalamt = l.Lcamount + l.Taxamt,
                        Fixunfix = "0",
                        Stimestamp = nowTime,
                        Loccode = "L1",
                        Usercode = cpy.Usercode
                    });
                }

                await _context.SaveChangesAsync(cancellationToken);

                await _ledgerPostingService.PostCurrencyPaymentLedgerAsync(cpy, cpy.Details, cancellationToken);
                await transaction.CommitAsync(cancellationToken);

                return cpy.Docno;
            });
        }
    }
}
