using GenbaseGoldReports.Application.Common.Interfaces;
using GenbaseGoldReports.Domain.Entities.Purchases;
using GenbaseGoldReports.Domain.Entities.Sales;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace GenbaseGoldReports.Application.Features.Purchases.Commands.CreateMetalPurchaseFixing
{
    public class CreateMetalPurchaseFixingCommandHandler : IRequestHandler<CreateMetalPurchaseFixingCommand, CreateMetalPurchaseFixingResult>
    {
        private readonly IApplicationDbContext _context;
        private readonly ILedgerPostingService _ledgerPostingService;

        public CreateMetalPurchaseFixingCommandHandler(IApplicationDbContext context, ILedgerPostingService ledgerPostingService)
        {
            _context = context;
            _ledgerPostingService = ledgerPostingService;
        }

        public async Task<CreateMetalPurchaseFixingResult> Handle(CreateMetalPurchaseFixingCommand request, CancellationToken cancellationToken)
        {
            const decimal ozFactor = 31.10350m;
            const decimal ttbGramsFactor = 116.6380m;

            var strategy = _context.Database.CreateExecutionStrategy();

            return await strategy.ExecuteAsync(async () =>
            {
                await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

                string doctype = string.IsNullOrWhiteSpace(request.Doctype) ? "MPF" : request.Doctype.Trim().ToUpper();
                string refdocno = request.Refdocno?.Trim() ?? string.Empty;

                if (!string.IsNullOrWhiteSpace(refdocno))
                {
                    var duplicateRef = await _context.Mpufs.AnyAsync(
                        x => x.Refdocno == refdocno,
                        cancellationToken);

                    if (duplicateRef)
                    {
                        throw new InvalidOperationException($"Reference number '{refdocno}' is already used by another fixing voucher.");
                    }
                }

                var docMaster = await _context.Docmsts
                    .FromSqlInterpolated($"SELECT * FROM docmst WITH (UPDLOCK, ROWLOCK) WHERE brncode = {request.Brncode} AND divcode = {request.Divcode} AND doctype = {doctype}")
                    .FirstOrDefaultAsync(cancellationToken);

                int nextDocNo = 1;
                if (docMaster != null)
                {
                    if (int.TryParse(docMaster.Lastdocno, out int lastNum))
                    {
                        nextDocNo = lastNum + 1;
                    }
                    docMaster.Lastdocno = nextDocNo.ToString();
                }
                else
                {
                    docMaster = new Docmst
                    {
                        Brncode = request.Brncode,
                        Divcode = request.Divcode,
                        Doctype = doctype,
                        Lastdocno = nextDocNo.ToString(),
                        Mdoctype = "MTL",
                        Sdoctype = doctype
                    };
                    _context.Docmsts.Add(docMaster);
                }

                var maxSlnoStr = await _context.Mpufs
                    .FromSqlRaw("SELECT TOP 1 * FROM mpuf ORDER BY CAST(slno AS BIGINT) DESC")
                    .Select(x => x.Slno)
                    .FirstOrDefaultAsync(cancellationToken);

                long nextSlnoLong = 1;
                if (!string.IsNullOrEmpty(maxSlnoStr) && long.TryParse(maxSlnoStr, out long parsedSlno))
                {
                    nextSlnoLong = parsedSlno + 1;
                }
                string nextSlno = nextSlnoLong.ToString();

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

                var mpuf = new Mpuf
                {
                    Brncode = request.Brncode,
                    Divcode = request.Divcode,
                    Doctype = doctype,
                    Docno = nextDocNo,
                    Slno = nextSlno,
                    Mdoctype = "MTL",
                    Sdoctype = doctype,
                    Docdate = request.Docdate.Date,
                    Stimestamp = currentTime,
                    Partycode = request.Partycode,
                    Partyname = request.Partyname,
                    Partytrn = request.Partytrn ?? string.Empty,
                    Addr1 = request.Addr1 ?? string.Empty,
                    Sman = sman,
                    Mtltype = "G",
                    Ratetype = rateType,
                    Gozrate = request.Gozrate,
                    Usdrate = effectiveUsdRate,
                    Ozfactor = ozFactor,
                    Gramrate = gramRate,
                    Gramratefc = gramRate,
                    Curr = request.Curr,
                    Curr1 = "0",
                    Currcode = request.Curr,
                    Currrate = request.Currrate,
                    Lccurr = request.Curr,
                    Currfc = "0",
                    Fixunfix = "FIXED",
                    Impexptype = impexptype,
                    Ishedging = (short)(request.Ishedging ? 1 : 0),
                    Autohedgingdocno = request.HedgingDocno,
                    Mpydocno = request.HedgingDocno.ToString(),
                    Refdocno = refdocno,
                    Narration = request.Narration ?? string.Empty,
                    Hnarration = request.Narration ?? string.Empty,
                    Loccode = "L001",
                    Usercode = "0"
                };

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
                        Docno = nextDocNo,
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
                        Docno = nextDocNo,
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

                _context.Mpufs.Add(mpuf);

                await _context.SaveChangesAsync(cancellationToken);
                await _ledgerPostingService.PostMetalPurchaseFixingLedgerAsync(mpuf, cancellationToken);
                await transaction.CommitAsync(cancellationToken);

                return new CreateMetalPurchaseFixingResult(nextDocNo, $"{doctype}-{nextDocNo}", grandTotal);
            });
        }
    }
}
