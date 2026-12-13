using Dapper;
using GenbaseGoldReports.Application.Common.Interfaces;
using GenbaseGoldReports.Domain.Entities.Accounting;
using GenbaseGoldReports.Domain.Entities.Sales;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace GenbaseGoldReports.Application.Features.Accounting.Commands.CreateCurrencyReceipt
{
    public class CreateCurrencyReceiptCommandHandler : IRequestHandler<CreateCurrencyReceiptCommand, int>
    {
        private readonly IApplicationDbContext _context;
        private readonly ILedgerPostingService _ledgerPostingService;

        public CreateCurrencyReceiptCommandHandler(
            IApplicationDbContext context,
            ILedgerPostingService ledgerPostingService)
        {
            _context = context;
            _ledgerPostingService = ledgerPostingService;
        }

        public async Task<int> Handle(CreateCurrencyReceiptCommand request, CancellationToken cancellationToken)
        {
            var strategy = _context.Database.CreateExecutionStrategy();

            return await strategy.ExecuteAsync(async () =>
            {
                await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

                string divcode = string.IsNullOrWhiteSpace(request.Divcode) ? "DV01" : request.Divcode;
                var docMaster = await _context.Docmsts
                    .FromSqlInterpolated($"SELECT * FROM docmst WITH (UPDLOCK, ROWLOCK) WHERE brncode = {request.Brncode} AND divcode = {divcode} AND doctype = {"CRC"}")
                    .FirstOrDefaultAsync(cancellationToken);

                int docno = 1;
                if (docMaster != null)
                {
                    if (int.TryParse(docMaster.Lastdocno, out int lastNum))
                    {
                        docno = lastNum + 1;
                    }
                    docMaster.Lastdocno = docno.ToString();
                }
                else
                {
                    docMaster = new Docmst
                    {
                        Brncode = request.Brncode,
                        Divcode = divcode,
                        Doctype = "CRC",
                        Lastdocno = docno.ToString(),
                        Mdoctype = "REC",
                        Sdoctype = "CRC"
                    };
                    _context.Docmsts.Add(docMaster);
                }

                decimal totalNetLc = request.Lines.Sum(l => l.Lcamount);
                decimal totalTax = request.Lines.Sum(l => l.Taxamt);
                decimal grandTotalLc = totalNetLc + totalTax;
                decimal rate = request.Currrate > 0m ? request.Currrate : 1m;
                decimal totalNetFc = Math.Round(totalNetLc / rate, 4);
                string nowTime = DateTime.UtcNow.ToString("HH:mm:ss");
                DateTime now = DateTime.UtcNow;

                var crc = new Crc
                {
                    Brncode = request.Brncode,
                    Divcode = divcode,
                    Mdoctype = "REC",
                    Sdoctype = "CRC",
                    Doctype = "CRC",
                    Docno = docno,
                    Slno = "100001",
                    Partycode = request.Partycode,
                    Curr = "0",
                    Currcode = request.Currcode,
                    Currrate = rate,
                    Totgrossamt = 0m,
                    Docdate = request.Docdate.Date,
                    Totnetamtfc = totalNetFc,
                    Totnetamtbc = totalNetLc,
                    Addr1 = "0",
                    Totamtfc = 0m,
                    Totaddamtfc = 0m,
                    Totdedamtfc = 0m,
                    Hnarration = request.Hnarration,
                    Allocamtbc = 0m,
                    Balamtbc = 0m,
                    Mainslno = 0,
                    Fccurr = request.Currcode,
                    Reference = string.IsNullOrWhiteSpace(request.Reference) ? "0" : request.Reference,
                    Loantype = "0",
                    Stimestamp = nowTime,
                    Timestamp = now,
                    Partyname = request.Partyname,
                    Taxamt2 = totalTax,
                    Brndocno = 0,
                    Gtotnetamtbc = grandTotalLc,
                    Formdocprn = 0m,
                    Printpdf = 0,
                    Fixunfix = "0",
                    Hideheading = 0,
                    Loccode = "L1",
                    Usercode = string.IsNullOrWhiteSpace(request.Usercode) ? "0" : request.Usercode
                };

                int lineIndex = 1;
                foreach (var l in request.Lines)
                {
                    decimal lRate = l.Currrate > 0m ? l.Currrate : rate;
                    decimal fcAmt = l.Fcamount > 0m ? l.Fcamount : Math.Round(l.Lcamount / lRate, 2);

                    crc.Details.Add(new Crcdet
                    {
                        Brncode = request.Brncode,
                        Divcode = divcode,
                        Mdoctype = "REC",
                        Sdoctype = "CRC",
                        Doctype = "CRC",
                        Docno = docno,
                        Slno = lineIndex++,
                        Gord = "0",
                        Accode = l.Accode,
                        Totalamt = l.Lcamount,
                        Discamt = 0m,
                        Totalnetamt = 0m,
                        Pcs = 0,
                        Grqty = 0m,
                        Totalrate = 0m,
                        Docdate = request.Docdate.Date,
                        Nfactor = 0,
                        Partycode = request.Partycode,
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
                        Brnfrom = request.Brncode,
                        Taxrate = l.Taxrate,
                        Lctotalamt = l.Lcamount + l.Taxamt,
                        Formdocprn = 0m,
                        Fixunfix = "0",
                        Stimestamp = nowTime,
                        Loccode = "L1",
                        Usercode = crc.Usercode
                    });
                }

                _context.Crcs.Add(crc);
                await _context.SaveChangesAsync(cancellationToken);

                await _ledgerPostingService.PostCurrencyReceiptLedgerAsync(crc, crc.Details, cancellationToken);
                await transaction.CommitAsync(cancellationToken);

                return docno;
            });
        }
    }
}
