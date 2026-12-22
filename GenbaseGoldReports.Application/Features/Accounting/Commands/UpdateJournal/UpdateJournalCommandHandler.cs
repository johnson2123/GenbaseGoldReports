using GenbaseGoldReports.Application.Common.Exceptions;
using GenbaseGoldReports.Application.Common.Interfaces;
using GenbaseGoldReports.Domain.Entities.Accounting;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace GenbaseGoldReports.Application.Features.Accounting.Commands.UpdateJournal
{
    public class UpdateJournalCommandHandler : IRequestHandler<UpdateJournalCommand, int>
    {
        private readonly IApplicationDbContext _context;
        private readonly ILedgerPostingService _ledgerPostingService;

        public UpdateJournalCommandHandler(
            IApplicationDbContext context,
            ILedgerPostingService ledgerPostingService)
        {
            _context = context;
            _ledgerPostingService = ledgerPostingService;
        }

        public async Task<int> Handle(UpdateJournalCommand request, CancellationToken cancellationToken)
        {
            var strategy = _context.Database.CreateExecutionStrategy();

            return await strategy.ExecuteAsync(async () =>
            {
                await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

                string divcode = string.IsNullOrWhiteSpace(request.Divcode) ? "DV01" : request.Divcode;

                var journal = await _context.Journals
                    .Include(x => x.Details)
                    .FirstOrDefaultAsync(x =>
                        x.Brncode == request.Brncode &&
                        x.Divcode == divcode &&
                        x.Doctype == "JRV" &&
                        x.Docno == request.Docno,
                        cancellationToken);

                if (journal == null)
                {
                    throw new NotFoundException(nameof(Journal), $"JRV-{request.Docno}");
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

                journal.Curr = request.Currcode ?? "AED";
                journal.Curr1 = request.Currcode ?? "AED";
                journal.Currcode = request.Currcode ?? "AED";
                journal.Currrate = rate;
                journal.Docdate = request.Docdate.Date;
                journal.Totnetamtfc = totalFc;
                journal.Totnetamtbc = totalLc;
                journal.Totamtfc = totalFc;
                journal.Lctotalamt = totalLc;
                journal.Fctotalamt = totalFc;
                journal.Totalamtdr = totalDr;
                journal.Totalamtcr = totalCr;
                journal.Diffamt = diffAmt;
                journal.Hnarration = request.Hnarration;
                journal.Jobref = string.IsNullOrWhiteSpace(request.Jobref) ? "0" : request.Jobref;
                journal.Stimestamp = nowTime;
                journal.Usercode = string.IsNullOrWhiteSpace(request.Usercode) ? "0" : request.Usercode;

                journal.Details.Clear();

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
                        Brncode = journal.Brncode,
                        Divcode = journal.Divcode,
                        Mdoctype = journal.Mdoctype,
                        Sdoctype = journal.Sdoctype,
                        Doctype = journal.Doctype,
                        Docno = journal.Docno,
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
                        Docdate = journal.Docdate,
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
                        Brnfrom = journal.Brncode,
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

                await _context.SaveChangesAsync(cancellationToken);

                await _ledgerPostingService.PostJournalLedgerAsync(journal, journal.Details, cancellationToken);
                await transaction.CommitAsync(cancellationToken);

                return journal.Docno;
            });
        }
    }
}
