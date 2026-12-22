using GenbaseGoldReports.Application.Common.Interfaces;
using GenbaseGoldReports.Domain.Entities.Accounting;
using GenbaseGoldReports.Domain.Entities.Sales;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace GenbaseGoldReports.Application.Features.Accounting.Commands.CreateJournal
{
    public class CreateJournalCommandHandler : IRequestHandler<CreateJournalCommand, int>
    {
        private readonly IApplicationDbContext _context;
        private readonly ILedgerPostingService _ledgerPostingService;

        public CreateJournalCommandHandler(
            IApplicationDbContext context,
            ILedgerPostingService ledgerPostingService)
        {
            _context = context;
            _ledgerPostingService = ledgerPostingService;
        }

        public async Task<int> Handle(CreateJournalCommand request, CancellationToken cancellationToken)
        {
            var strategy = _context.Database.CreateExecutionStrategy();

            return await strategy.ExecuteAsync(async () =>
            {
                await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

                string divcode = string.IsNullOrWhiteSpace(request.Divcode) ? "DV01" : request.Divcode;

                // Pessimistic locking for atomic voucher numbering
                var docMaster = await _context.Docmsts
                    .FromSqlInterpolated($"SELECT * FROM docmst WITH (UPDLOCK, ROWLOCK) WHERE brncode = {request.Brncode} AND divcode = {divcode} AND doctype = {"JRV"}")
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
                        Doctype = "JRV",
                        Lastdocno = docno.ToString(),
                        Mdoctype = "JRV",
                        Sdoctype = "JRV"
                    };
                    _context.Docmsts.Add(docMaster);
                }

                decimal rate = request.Currrate > 0m ? request.Currrate : 1m;
                decimal totalDr = request.Lines
                    .Where(l => string.Equals(l.Drcr, "Dr", StringComparison.OrdinalIgnoreCase))
                    .Sum(l => l.Lctotalamt > 0m ? l.Lctotalamt : (l.Lcamount + l.Taxamt));

                decimal totalCr = request.Lines
                    .Where(l => string.Equals(l.Drcr, "Cr", StringComparison.OrdinalIgnoreCase))
                    .Sum(l => l.Lctotalamt > 0m ? l.Lctotalamt : (l.Lcamount + l.Taxamt));

                decimal diffAmt = Math.Abs(totalDr - totalCr);
                decimal totalLc = Math.Max(totalDr, totalCr);
                decimal totalFc = rate > 0m ? Math.Round(totalLc / rate, 2) : totalLc;
                string nowTime = DateTime.UtcNow.ToString("HH:mm:ss");

                var journal = new Journal
                {
                    Brncode = request.Brncode,
                    Divcode = divcode,
                    Mdoctype = "JRV",
                    Sdoctype = "JRV",
                    Doctype = "JRV",
                    Docno = docno,
                    Slno = "100001",
                    Partycode = "0",
                    Curr = request.Currcode ?? "AED",
                    Curr1 = request.Currcode ?? "AED",
                    Currcode = request.Currcode ?? "AED",
                    Currrate = rate,
                    Docdate = request.Docdate.Date,
                    Totnetamtfc = totalFc,
                    Totnetamtbc = totalLc,
                    Addr1 = "0",
                    Totamtfc = totalFc,
                    Totaddamtfc = 0m,
                    Totdedamtfc = 0m,
                    Hnarration = request.Hnarration,
                    Lctotalamt = totalLc,
                    Fctotalamt = totalFc,
                    Totalamtdr = totalDr,
                    Totalamtcr = totalCr,
                    Diffamt = diffAmt,
                    Jobref = string.IsNullOrWhiteSpace(request.Jobref) ? "0" : request.Jobref,
                    Profitjv = 0,
                    Fixingprofit = 0m,
                    Printpdf = 0,
                    Fixunfix = "0",
                    Stimestamp = nowTime,
                    Loccode = "L001",
                    Usercode = string.IsNullOrWhiteSpace(request.Usercode) ? "0" : request.Usercode
                };

                // Derive default contra counterpart for 2-line entries
                string firstDrAccode = request.Lines.FirstOrDefault(l => string.Equals(l.Drcr, "Dr", StringComparison.OrdinalIgnoreCase))?.Accode ?? "0";
                string firstCrAccode = request.Lines.FirstOrDefault(l => string.Equals(l.Drcr, "Cr", StringComparison.OrdinalIgnoreCase))?.Accode ?? "0";

                int lineIndex = 1;
                foreach (var l in request.Lines)
                {
                    bool isDr = string.Equals(l.Drcr, "Dr", StringComparison.OrdinalIgnoreCase);
                    decimal lRate = l.Currrate > 0m ? l.Currrate : rate;
                    decimal lNetLc = l.Lctotalamt > 0m ? l.Lctotalamt : (l.Lcamount + l.Taxamt);
                    decimal lNetFc = l.Fcamount > 0m ? l.Fcamount : (lRate > 0m ? Math.Round(lNetLc / lRate, 2) : lNetLc);

                    string contraAccount = !string.IsNullOrWhiteSpace(l.Partycode) && l.Partycode != "0"
                        ? l.Partycode
                        : (isDr ? firstCrAccode : firstDrAccode);

                    journal.Details.Add(new Journaldet
                    {
                        Brncode = request.Brncode,
                        Divcode = divcode,
                        Mdoctype = "JRV",
                        Sdoctype = "JRV",
                        Doctype = "JRV",
                        Docno = docno,
                        Slno = lineIndex++,
                        Gord = "0",
                        Stkcode = "0",
                        Accode = l.Accode,
                        Totalamt = lNetLc,
                        Discamt = 0m,
                        Totalnetamt = lNetLc,
                        Pcs = 0,
                        Grqty = 0m,
                        Totalrate = 0m,
                        Docdate = request.Docdate.Date,
                        Nfactor = 0,
                        Partycode = contraAccount,
                        Ddchno = "0",
                        Ddchbank = "0",
                        Lcamount = l.Lcamount,
                        Fcamount = lNetFc,
                        Uniqueid = 1m,
                        Acnat = isDr ? "1" : "2",
                        Refcode = "0",
                        Allocamt = 0m,
                        Lcamountdr = isDr ? lNetLc : 0m,
                        Fcamountdr = isDr ? lNetFc : 0m,
                        Lcamountcr = !isDr ? lNetLc : 0m,
                        Fcamountcr = !isDr ? lNetFc : 0m,
                        Drcr = isDr ? "Dr" : "Cr",
                        Mdrcr = string.Equals(l.Mdrcr, "Cr", StringComparison.OrdinalIgnoreCase) ? "Cr" : "Dr",
                        Purity = 0m,
                        Puqty = l.Puqty,
                        Mtlcode = string.IsNullOrWhiteSpace(l.Mtlcode) ? "G" : l.Mtlcode,
                        Lnarration = l.Lnarration,
                        Curr = l.Currcode ?? "AED",
                        Macnat = "1",
                        Mtltype = string.IsNullOrWhiteSpace(l.Mtltype) ? "G" : l.Mtltype,
                        Jobref = string.IsNullOrWhiteSpace(l.Jobref) ? "0" : l.Jobref,
                        Currrate = lRate,
                        Fccurr = l.Currcode ?? "AED",
                        Exdiff = 0m,
                        Currcode = l.Currcode ?? "AED",
                        Taxrate = l.Taxrate,
                        Taxamt = l.Taxamt,
                        Trnno = "0",
                        Partytrn = "0",
                        Xcurrlossgain = 0m,
                        Xcurrlossgainlc = 0m,
                        Xcurr = "0",
                        Currfc = l.Currcode ?? "AED",
                        Brnfrom = request.Brncode,
                        Cctype = "0",
                        Cccode = "0",
                        Lctotalamt = lNetLc,
                        Slno2 = 0,
                        Stimestamp = nowTime,
                        Fixunfix = "0",
                        Loccode = "L001",
                        Usercode = journal.Usercode
                    });
                }

                _context.Journals.Add(journal);
                await _context.SaveChangesAsync(cancellationToken);

                await _ledgerPostingService.PostJournalLedgerAsync(journal, journal.Details, cancellationToken);
                await transaction.CommitAsync(cancellationToken);

                return docno;
            });
        }
    }
}
