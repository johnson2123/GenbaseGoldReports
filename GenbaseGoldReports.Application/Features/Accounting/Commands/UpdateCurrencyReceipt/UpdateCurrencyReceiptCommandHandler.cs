using GenbaseGoldReports.Application.Common.Exceptions;
using GenbaseGoldReports.Application.Common.Interfaces;
using GenbaseGoldReports.Domain.Entities.Accounting;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace GenbaseGoldReports.Application.Features.Accounting.Commands.UpdateCurrencyReceipt
{
    public class UpdateCurrencyReceiptCommandHandler : IRequestHandler<UpdateCurrencyReceiptCommand, int>
    {
        private readonly IApplicationDbContext _context;
        private readonly ILedgerPostingService _ledgerPostingService;

        public UpdateCurrencyReceiptCommandHandler(
            IApplicationDbContext context,
            ILedgerPostingService ledgerPostingService)
        {
            _context = context;
            _ledgerPostingService = ledgerPostingService;
        }

        public async Task<int> Handle(UpdateCurrencyReceiptCommand request, CancellationToken cancellationToken)
        {
            var strategy = _context.Database.CreateExecutionStrategy();

            return await strategy.ExecuteAsync(async () =>
            {
                await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

                string divcode = string.IsNullOrWhiteSpace(request.Divcode) ? "DV01" : request.Divcode;

                var crc = await _context.Crcs
                    .Include(x => x.Details)
                    .FirstOrDefaultAsync(x =>
                        x.Brncode == request.Brncode &&
                        x.Divcode == divcode &&
                        x.Doctype == "CRC" &&
                        x.Docno == request.Docno,
                        cancellationToken);

                if (crc == null)
                {
                    throw new NotFoundException(nameof(Crc), $"CRC-{request.Docno}");
                }

                decimal totalNetLc = request.Lines.Sum(l => l.Lcamount);
                decimal totalTax = request.Lines.Sum(l => l.Taxamt);
                decimal grandTotalLc = totalNetLc + totalTax;
                decimal rate = request.Currrate > 0m ? request.Currrate : 1m;
                decimal totalNetFc = Math.Round(totalNetLc / rate, 4);
                string nowTime = DateTime.UtcNow.ToString("HH:mm:ss");
                DateTime now = DateTime.UtcNow;

                crc.Partycode = request.Partycode;
                crc.Partyname = request.Partyname;
                crc.Currcode = request.Currcode;
                crc.Fccurr = request.Currcode;
                crc.Currrate = rate;
                crc.Docdate = request.Docdate.Date;
                crc.Totnetamtfc = totalNetFc;
                crc.Totnetamtbc = totalNetLc;
                crc.Taxamt2 = totalTax;
                crc.Gtotnetamtbc = grandTotalLc;
                crc.Hnarration = request.Hnarration;
                crc.Reference = string.IsNullOrWhiteSpace(request.Reference) ? "0" : request.Reference;
                crc.Stimestamp = nowTime;
                crc.Timestamp = now;
                crc.Usercode = string.IsNullOrWhiteSpace(request.Usercode) ? "0" : request.Usercode;

                crc.Details.Clear();

                int lineIndex = 1;
                foreach (var l in request.Lines)
                {
                    decimal lRate = l.Currrate > 0m ? l.Currrate : rate;
                    decimal fcAmt = l.Fcamount > 0m ? l.Fcamount : Math.Round(l.Lcamount / lRate, 2);

                    crc.Details.Add(new Crcdet
                    {
                        Brncode = crc.Brncode,
                        Divcode = crc.Divcode,
                        Mdoctype = crc.Mdoctype,
                        Sdoctype = crc.Sdoctype,
                        Doctype = crc.Doctype,
                        Docno = crc.Docno,
                        Slno = lineIndex++,
                        Gord = "0",
                        Accode = l.Accode,
                        Totalamt = l.Lcamount,
                        Discamt = 0m,
                        Totalnetamt = 0m,
                        Pcs = 0,
                        Grqty = 0m,
                        Totalrate = 0m,
                        Docdate = crc.Docdate,
                        Nfactor = 0,
                        Partycode = crc.Partycode,
                        Ddchno = string.IsNullOrWhiteSpace(l.Ddchno) ? "0" : l.Ddchno,
                        Ddchbank = string.IsNullOrWhiteSpace(l.Ddchbank) ? "0" : l.Ddchbank,
                        Lcamount = l.Lcamount,
                        Fcamount = fcAmt,
                        Uniqueid = 1m,
                        Curraccode = "0",
                        Currsohcode = "0",
                        Currcohcode = "0",
                        Fixrate = 0m,
                        Currrate = lRate,
                        Allocamt = 0m,
                        Jobcode = "0",
                        Jobamount = 0m,
                        Curr = l.Currcode,
                        Drcr = "Cr",
                        Acnat = "2",
                        Brnaccode = l.Accode,
                        Lnarration = l.Lnarration,
                        Macnat = "0",
                        Puqty = 0m,
                        Ddchdate = l.Ddchdate ?? now,
                        Currcode = l.Currcode,
                        Amountlc = 0m,
                        Paymode = string.IsNullOrWhiteSpace(l.Paymode) ? "Cash" : l.Paymode,
                        Fccurr = l.Currcode,
                        Exdiff = 0m,
                        Depbank = "0",
                        Isposted = 0,
                        Taxamt = l.Taxamt,
                        Mkgamtrec = 0m,
                        Taxamtrec = 0m,
                        Otheramtrec = 0m,
                        Partytrn = "0",
                        Currfc = l.Currcode,
                        Brnfrom = crc.Brncode,
                        Taxrate = l.Taxrate,
                        Lctotalamt = l.Lcamount + l.Taxamt,
                        Formdocprn = 0m,
                        Fixunfix = "0",
                        Stimestamp = nowTime,
                        Loccode = "L1",
                        Usercode = crc.Usercode
                    });
                }

                await _context.SaveChangesAsync(cancellationToken);

                await _ledgerPostingService.PostCurrencyReceiptLedgerAsync(crc, crc.Details, cancellationToken);
                await transaction.CommitAsync(cancellationToken);

                return crc.Docno;
            });
        }
    }
}
