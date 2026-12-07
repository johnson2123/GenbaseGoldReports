using GenbaseGoldReports.Application.Common.Interfaces;
using GenbaseGoldReports.Domain.Entities.Purchases;
using GenbaseGoldReports.Domain.Entities.Sales;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace GenbaseGoldReports.Application.Features.Purchases.Commands.UpdateMetalPurchaseFixing
{
    public class UpdateMetalPurchaseFixingCommandHandler : IRequestHandler<UpdateMetalPurchaseFixingCommand, UpdateMetalPurchaseFixingResult>
    {
        private readonly IApplicationDbContext _context;
        private readonly ILedgerPostingService _ledgerPostingService;

        public UpdateMetalPurchaseFixingCommandHandler(IApplicationDbContext context, ILedgerPostingService ledgerPostingService)
        {
            _context = context;
            _ledgerPostingService = ledgerPostingService;
        }

        public async Task<UpdateMetalPurchaseFixingResult> Handle(UpdateMetalPurchaseFixingCommand request, CancellationToken cancellationToken)
        {
            const decimal ozFactor = 31.10350m;
            const decimal ttbGramsFactor = 116.6380m;

            var strategy = _context.Database.CreateExecutionStrategy();

            return await strategy.ExecuteAsync(async () =>
            {
                await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

                string doctype = string.IsNullOrWhiteSpace(request.Doctype) ? "MPF" : request.Doctype.Trim().ToUpper();
                string refdocno = request.Refdocno?.Trim() ?? string.Empty;

                var mpuf = await _context.Mpufs
                    .Include(x => x.Details)
                    .FirstOrDefaultAsync(x =>
                        x.Brncode == request.Brncode &&
                        x.Divcode == request.Divcode &&
                        x.Doctype == doctype &&
                        x.Docno == request.Docno,
                        cancellationToken);

                if (mpuf == null)
                {
                    throw new KeyNotFoundException($"Metal purchase fixing voucher {doctype}-{request.Docno} was not found.");
                }

                if (!string.IsNullOrWhiteSpace(refdocno))
                {
                    var duplicateRef = await _context.Mpufs.AnyAsync(
                        x => x.Refdocno == refdocno &&
                             !(x.Brncode == request.Brncode &&
                               x.Divcode == request.Divcode &&
                               x.Doctype == doctype &&
                               x.Docno == request.Docno),
                        cancellationToken);

                    if (duplicateRef)
                    {
                        throw new InvalidOperationException($"Reference number '{refdocno}' is already used by another fixing voucher.");
                    }
                }

                decimal effectiveUsdRate = request.Usdrate > 0 ? request.Usdrate : 3.67400m;
                string rateType = (request.Ratetype ?? "GOZ").ToUpper();
                decimal gramRate = rateType switch
                {
                    "GMS" => Math.Round(request.Gozrate, 7),
                    "TTB" => Math.Round(request.Gozrate / ttbGramsFactor, 7),
                    _ => Math.Round((request.Gozrate / ozFactor) * effectiveUsdRate, 7)
                };

                var currentTime = DateTime.UtcNow.ToString("HH:mm:ss");
                string impexptype = string.IsNullOrEmpty(request.Impexptype) ? "LOCPUR" : request.Impexptype;
                string sman = string.IsNullOrEmpty(request.Sman) ? "0" : request.Sman;

                mpuf.Docdate = request.Docdate.Date;
                mpuf.Stimestamp = currentTime;
                mpuf.Partycode = request.Partycode;
                mpuf.Partyname = request.Partyname;
                mpuf.Partytrn = request.Partytrn ?? string.Empty;
                mpuf.Addr1 = request.Addr1 ?? string.Empty;
                mpuf.Sman = sman;
                mpuf.Ratetype = rateType;
                mpuf.Gozrate = request.Gozrate;
                mpuf.Usdrate = effectiveUsdRate;
                mpuf.Ozfactor = ozFactor;
                mpuf.Gramrate = gramRate;
                mpuf.Gramratefc = gramRate;
                mpuf.Curr = request.Curr;
                mpuf.Currcode = request.Curr;
                mpuf.Currrate = request.Currrate;
                mpuf.Lccurr = request.Curr;
                mpuf.Fixunfix = "FIXED";
                mpuf.Impexptype = impexptype;
                mpuf.Ishedging = (short)(request.Ishedging ? 1 : 0);
                mpuf.Autohedgingdocno = request.HedgingDocno;
                mpuf.Mpydocno = request.HedgingDocno.ToString();
                mpuf.Refdocno = refdocno;
                mpuf.Narration = request.Narration ?? string.Empty;
                mpuf.Hnarration = request.Narration ?? string.Empty;

                _context.Mpufdets.RemoveRange(mpuf.Details);

                var existingStockTrans = await _context.Stocktransdets
                    .Where(x =>
                        x.Brncode == request.Brncode &&
                        x.Divcode == request.Divcode &&
                        x.Doctype == doctype &&
                        x.Docno == request.Docno)
                    .ToListAsync(cancellationToken);

                if (existingStockTrans.Count > 0)
                {
                    _context.Stocktransdets.RemoveRange(existingStockTrans);
                }

                int lineIndex = 1;
                decimal totalGrossWt = 0;
                decimal totalPureWt = 0;
                decimal totalMetalAmt = 0;
                decimal totalMetalTax = 0;

                foreach (var line in request.Lines)
                {
                    decimal effectivePurity = line.Apurity > 0 ? line.Apurity : 0.995m;
                    decimal pureWt = Math.Round(line.Grqty * effectivePurity, 3);
                    decimal mtlAmt = Math.Round(pureWt * gramRate, 2);
                    decimal mtlTax = Math.Round(mtlAmt * (line.Mtltaxrate / 100m), 2);
                    decimal lineTotal = mtlAmt + mtlTax;

                    totalGrossWt += line.Grqty;
                    totalPureWt += pureWt;
                    totalMetalAmt += mtlAmt;
                    totalMetalTax += mtlTax;

                    mpuf.Details.Add(new Mpufdet
                    {
                        Brncode = request.Brncode,
                        Divcode = request.Divcode,
                        Doctype = doctype,
                        Docno = request.Docno,
                        Slno = lineIndex,
                        Slno2 = lineIndex,
                        Nfactor = 1,
                        Nfactor2 = 0,
                        Mdoctype = "MTL",
                        Sdoctype = doctype,
                        Docdate = request.Docdate.Date,
                        Stimestamp = currentTime,
                        Partycode = request.Partycode,
                        Suppcode = request.Partycode,
                        Partytrn = request.Partytrn ?? string.Empty,
                        Impexptype = impexptype,
                        Fixunfix = "FIXED",
                        Stkcode = "FIX",
                        Stksubcode = "FIX",
                        Itemcode = line.Stkcode,
                        Pieces = line.Pieces,
                        Pcs = line.Pieces,
                        Grqty = line.Grqty,
                        Apurity = effectivePurity,
                        Spurity = effectivePurity,
                        Puqty = pureWt,
                        Mkgrate = 0m,
                        Mkgamt = 0m,
                        Mtlrate = gramRate,
                        Mtlamt = mtlAmt,
                        Mtlratefc = gramRate,
                        Mtlamtfc = mtlAmt,
                        Mtlamtlc = mtlAmt,
                        Mtltaxamt = mtlTax,
                        Taxamt = mtlTax,
                        Totalamt = lineTotal,
                        Gtotalamt = lineTotal,
                        Amount = lineTotal,
                        Amountlc = lineTotal,
                        Lcamount = lineTotal,
                        Fcamount = lineTotal,
                        Totalamtlc = lineTotal,
                        Totalamtfc = lineTotal,
                        Totnetamtfc = lineTotal,
                        Currcode = request.Curr,
                        Currrate = request.Currrate,
                        Currlc = request.Curr,
                        Curr = request.Curr,
                        Loccode = "L001",
                        Usercode = "0",
                        Mtltype = "G",
                        Gord = "0",
                        Gozrate = request.Gozrate,
                        Ozrate = request.Gozrate,
                        Usdrate = effectiveUsdRate,
                        Ozfactor = ozFactor
                    });

                    _context.Stocktransdets.Add(new Stocktransdet
                    {
                        Brncode = request.Brncode,
                        Divcode = request.Divcode,
                        Doctype = doctype,
                        Docno = request.Docno,
                        Slno = lineIndex,
                        Slno2 = lineIndex,
                        Gord = "0",
                        Nfactor = 1,
                        Nfactor2 = 0,
                        Mdoctype = "MTL",
                        Sdoctype = doctype,
                        Docdate = request.Docdate.Date,
                        Timestamp = DateTime.UtcNow,
                        Ts = DateTime.UtcNow,
                        Stimestamp = currentTime,
                        Partycode = request.Partycode,
                        Partytrn = request.Partytrn ?? string.Empty,
                        Impexptype = impexptype,
                        Fixunfix = "FIXED",
                        Sman = sman,
                        Stkcode = "FIX",
                        Stksubcode = "FIX",
                        Pieces = line.Pieces,
                        Pcs = line.Pieces,
                        Grqty = line.Grqty,
                        Apurity = effectivePurity,
                        Spurity = effectivePurity,
                        Puqty = pureWt,
                        Puloss = 0m,
                        Mkgrate = 0m,
                        Mkgamt = 0m,
                        Mtlrate = gramRate,
                        Mtlamt = mtlAmt,
                        Mtlqty = mtlAmt,
                        Mkgtaxamt = 0m,
                        Taxamt = mtlTax,
                        Taxableamt = mtlAmt,
                        Amount = lineTotal,
                        Totalamt = lineTotal,
                        Gtotalamt = lineTotal,
                        Lcamount = lineTotal,
                        Fcamount = lineTotal,
                        Amountlc = lineTotal,
                        Mkgamtlc = 0m,
                        Mtlamtlc = mtlAmt,
                        Totalamtlc = lineTotal,
                        Currcode = request.Curr,
                        Currrate = request.Currrate,
                        Loccode = "L001",
                        Usercode = "0",
                        Mtltype = "G",
                        Gozrate = request.Gozrate,
                        Usdrate = effectiveUsdRate
                    });

                    lineIndex++;
                }

                decimal grandTotal = totalMetalAmt + totalMetalTax + request.Premiumamount - request.Discountamount;

                mpuf.Totgrqty = totalGrossWt;
                mpuf.Totpuqty = totalPureWt;
                mpuf.Totmkgamt = 0m;
                mpuf.Makingvalue = 0m;
                mpuf.Totalmtlamt = totalMetalAmt;
                mpuf.Goldamt = totalMetalAmt;
                mpuf.Mtltaxamt = totalMetalTax;
                mpuf.Totaltaxamt = totalMetalTax;
                mpuf.Totalvat = totalMetalTax;
                mpuf.Totaltaxableamt = totalMetalAmt;
                mpuf.Totgrossamt = grandTotal;
                mpuf.Gtotalamt = grandTotal;
                mpuf.Totalamount = grandTotal;

                mpuf.Partyamount = grandTotal;
                mpuf.Totnetamtbc = grandTotal;
                mpuf.Totnetamtfc = request.Currrate > 0 ? Math.Round(grandTotal / request.Currrate, 4) : grandTotal;
                mpuf.Partyamountfc = mpuf.Totnetamtfc;
                mpuf.Totalpartyamt = grandTotal;

                mpuf.Premiumperc = request.Premiumperc;
                mpuf.Premiumamount = request.Premiumamount;
                mpuf.Discountperc = request.Discountperc;
                mpuf.Discountamount = request.Discountamount;

                await _context.SaveChangesAsync(cancellationToken);
                await _ledgerPostingService.PostMetalPurchaseFixingLedgerAsync(mpuf, cancellationToken);
                await transaction.CommitAsync(cancellationToken);

                return new UpdateMetalPurchaseFixingResult(request.Docno, $"{doctype}-{request.Docno}", grandTotal);
            });
        }
    }
}
