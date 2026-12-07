using GenbaseGoldReports.Application.Common.Interfaces;
using GenbaseGoldReports.Domain.Entities.Purchases;
using GenbaseGoldReports.Domain.Entities.Sales;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace GenbaseGoldReports.Application.Features.Purchases.Commands.CreateMetalPurchase
{
    public class CreateMetalPurchaseCommandHandler : IRequestHandler<CreateMetalPurchaseCommand, CreateMetalPurchaseResult>
    {
        private readonly IApplicationDbContext _context;
        private readonly ILedgerPostingService _ledgerPostingService;

        public CreateMetalPurchaseCommandHandler(IApplicationDbContext context, ILedgerPostingService ledgerPostingService)
        {
            _context = context;
            _ledgerPostingService = ledgerPostingService;
        }

        public async Task<CreateMetalPurchaseResult> Handle(CreateMetalPurchaseCommand request, CancellationToken cancellationToken)
        {
            const decimal ozFactor = 31.10350m;
            const decimal ttbGramsFactor = 116.6380m;

            var strategy = _context.Database.CreateExecutionStrategy();

            return await strategy.ExecuteAsync(async () =>
            {
                await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

                string doctype = string.IsNullOrWhiteSpace(request.Doctype) ? "MPU" : request.Doctype.Trim().ToUpper();
                string impexptype = string.IsNullOrWhiteSpace(request.Impexptype) ? "B2BPUR" : request.Impexptype.Trim();
                string sman = string.IsNullOrWhiteSpace(request.Sman) ? "0" : request.Sman.Trim();
                string refdocno = request.Refdocno?.Trim() ?? string.Empty;

                if (!string.IsNullOrWhiteSpace(refdocno))
                {
                    bool refExists = await _context.Mpurs.AnyAsync(p => p.Refdocno == refdocno, cancellationToken);
                    if (refExists)
                        throw new InvalidOperationException($"Reference Doc No '{refdocno}' already exists.");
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
                        Mdoctype = "MPU",
                        Sdoctype = doctype
                    };
                    _context.Docmsts.Add(docMaster);
                }

                var maxSlnoStr = await _context.Mpurs
                    .FromSqlRaw("SELECT TOP 1 * FROM mpur ORDER BY CAST(slno AS BIGINT) DESC")
                    .Select(x => x.Slno)
                    .FirstOrDefaultAsync(cancellationToken);

                long nextSlnoLong = 1;
                if (!string.IsNullOrEmpty(maxSlnoStr) && long.TryParse(maxSlnoStr, out long parsedSlno))
                {
                    nextSlnoLong = parsedSlno + 1;
                }
                string nextSlno = nextSlnoLong.ToString();

                decimal effectiveUsdRate = request.Usdrate > 0 ? request.Usdrate : 3.67400m;
                string rateType = (request.Ratetype ?? "GMS").ToUpper();
                decimal gramRate = rateType switch
                {
                    "GMS" => Math.Round(request.Gozrate, 7),
                    "TTB" => Math.Round(request.Gozrate / ttbGramsFactor, 7),
                    _ => Math.Round((request.Gozrate / ozFactor) * effectiveUsdRate, 7)
                };

                var currentTime = DateTime.UtcNow.ToString("HH:mm:ss");
                int autoHedgingDocNo = int.TryParse(request.HedgingDocno, out int parsedHedging) ? parsedHedging : 0;

                var mpur = new Mpur
                {
                    Brncode = request.Brncode,
                    Divcode = request.Divcode,
                    Doctype = doctype,
                    Docno = nextDocNo,
                    Slno = nextSlno,
                    Mdoctype = "MPU",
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
                    Curr = request.Curr,
                    Curr1 = "0",
                    Currcode = request.Curr,
                    Currrate = request.Currrate,
                    Lccurr = request.Curr,
                    Basecurr = request.Curr,
                    Fixunfix = request.Fixunfix,
                    Impexptype = impexptype,
                    Ishedging = (short)(request.Ishedging ? 1 : 0),
                    Autohedgingdocno = autoHedgingDocNo,
                    Mpydocno = request.HedgingDocno ?? string.Empty,
                    Refdocno = refdocno,
                    Narration = request.Narration ?? string.Empty,
                    Hnarration = request.Narration ?? string.Empty,
                    Loccode = "L1",
                    Usercode = "0"
                };

                int lineIndex = 1;
                decimal totalGrossWt = 0m;
                decimal totalPureWt = 0m;
                decimal totalPcs = 0m;
                decimal totalMakingAmt = 0m;
                decimal totalMetalAmt = 0m;
                decimal totalMakingTax = 0m;
                decimal totalMetalTax = 0m;

                foreach (var line in request.Lines)
                {
                    decimal effectivePurity = line.Apurity > 0 ? line.Apurity : 0.920m;
                    decimal pureWt = Math.Round(line.Grqty * effectivePurity, 3);
                    decimal mkgAmt = Math.Round(line.Grqty * line.Mkgrate, 2);
                    decimal mtlAmt = Math.Round(pureWt * gramRate, 2);
                    decimal mkgTax = Math.Round(mkgAmt * (line.Mkgtaxrate / 100m), 2);
                    decimal mtlTax = Math.Round(mtlAmt * (line.Mtltaxrate / 100m), 2);
                    decimal lineTax = mkgTax + mtlTax;
                    decimal lineTotal = mtlAmt + mkgAmt + lineTax;
                    string stksubcode = string.IsNullOrEmpty(line.Stksubcode) ? line.Stkcode : line.Stksubcode;

                    totalGrossWt += line.Grqty;
                    totalPureWt += pureWt;
                    totalPcs += line.Pieces;
                    totalMakingAmt += mkgAmt;
                    totalMetalAmt += mtlAmt;
                    totalMakingTax += mkgTax;
                    totalMetalTax += mtlTax;

                    mpur.Details.Add(new Mpurdet
                    {
                        Brncode = request.Brncode,
                        Divcode = request.Divcode,
                        Doctype = doctype,
                        Docno = nextDocNo,
                        Slno = lineIndex,
                        Slno2 = lineIndex,
                        Nfactor = 1,
                        Nfactor2 = 0,
                        Gord = "0",
                        Mdoctype = "MPU",
                        Sdoctype = doctype,
                        Docdate = request.Docdate.Date,
                        Stimestamp = currentTime,
                        Partycode = request.Partycode,
                        Suppcode = request.Partycode,
                        Partytrn = request.Partytrn ?? string.Empty,
                        Impexptype = impexptype,
                        Fixunfix = request.Fixunfix,
                        Sman = sman,
                        Stkcode = line.Stkcode,
                        Stksubcode = stksubcode,
                        Pieces = line.Pieces,
                        Pcs = line.Pieces,
                        Grqty = line.Grqty,
                        Apurity = effectivePurity,
                        Spurity = effectivePurity,
                        Puqty = pureWt,
                        Mkgrate = line.Mkgrate,
                        Mkgamt = mkgAmt,
                        Mtlrate = gramRate,
                        Mtlamt = mtlAmt,
                        Mkgtaxamt = mkgTax,
                        Mtltaxamt = mtlTax,
                        Taxamt = lineTax,
                        Totalamt = lineTotal,
                        Amount = lineTotal,
                        Gtotalamt = lineTotal,
                        Lcamount = lineTotal,
                        Fcamount = lineTotal,
                        Amountlc = lineTotal,
                        Mkgamtlc = mkgAmt,
                        Mtlamtlc = mtlAmt,
                        Totalamtlc = lineTotal,
                        Currcode = request.Curr,
                        Currrate = request.Currrate,
                        Currlc = request.Curr,
                        Loccode = "L1",
                        Usercode = "0",
                        Mtltype = "G",
                        Rate = request.Gozrate,
                        Ratetype = rateType,
                        Gozrate = request.Gozrate,
                        Usdrate = effectiveUsdRate,
                        Purdoctype = doctype,
                        Purdocno = nextDocNo,
                        Purslno = lineIndex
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
                        Mdoctype = "MPU",
                        Sdoctype = doctype,
                        Docdate = request.Docdate.Date,
                        Timestamp = DateTime.UtcNow,
                        Ts = DateTime.UtcNow,
                        Stimestamp = currentTime,
                        Partycode = request.Partycode,
                        Partytrn = request.Partytrn ?? string.Empty,
                        Impexptype = impexptype,
                        Fixunfix = request.Fixunfix,
                        Sman = sman,
                        Stkcode = line.Stkcode,
                        Stksubcode = stksubcode,
                        Pieces = line.Pieces,
                        Pcs = line.Pieces,
                        Grqty = line.Grqty,
                        Apurity = effectivePurity,
                        Spurity = effectivePurity,
                        Puqty = pureWt,
                        Puloss = 0m,
                        Mkgrate = line.Mkgrate,
                        Mkgamt = mkgAmt,
                        Mtlrate = gramRate,
                        Mtlamt = mtlAmt,
                        Mtlqty = mtlAmt,
                        Mkgtaxamt = mkgTax,
                        Taxamt = lineTax,
                        Taxableamt = mkgAmt,
                        Amount = lineTotal,
                        Totalamt = lineTotal,
                        Gtotalamt = lineTotal,
                        Lcamount = lineTotal,
                        Fcamount = lineTotal,
                        Amountlc = lineTotal,
                        Mkgamtlc = mkgAmt,
                        Mtlamtlc = mtlAmt,
                        Totalamtlc = lineTotal,
                        Currcode = request.Curr,
                        Currrate = request.Currrate,
                        Loccode = "L1",
                        Usercode = "0",
                        Mtltype = "G",
                        Gozrate = request.Gozrate,
                        Usdrate = effectiveUsdRate
                    });

                    lineIndex++;
                }

                decimal totalTaxAmt = totalMakingTax + totalMetalTax;
                decimal grandTotal = totalMetalAmt + totalMakingAmt + totalTaxAmt + request.Premiumamount - request.Discountamount;

                decimal partyAmount = request.Fixunfix == "FIX"
                    ? grandTotal
                    : totalMakingAmt + totalMakingTax;

                mpur.Totpcs = totalPcs;
                mpur.Pieces = totalPcs;
                mpur.Totgrqty = totalGrossWt;
                mpur.Totpuqty = totalPureWt;
                mpur.Totmkgamt = totalMakingAmt;
                mpur.Totalmakingamount = totalMakingAmt;
                mpur.Totalmtlamt = totalMetalAmt;
                mpur.Totalmetalamount = totalMetalAmt;
                mpur.Tottaxamt = totalTaxAmt;
                mpur.Totalvatamount = totalTaxAmt;
                mpur.Totgrossamt = grandTotal;
                mpur.Gtotalamt = grandTotal;
                mpur.Totalamount = grandTotal;

                mpur.Mkgtaxamt = totalMakingTax;
                mpur.Mkgtaxableamt = totalMakingAmt;
                mpur.Mtltaxamt = totalMetalTax;
                mpur.Totaltaxableamt = totalMakingAmt + totalMetalAmt;

                mpur.Partyamount = partyAmount;
                mpur.Totnetamtbc = partyAmount;
                mpur.Totnetamtfc = request.Currrate > 0 ? Math.Round(partyAmount / request.Currrate, 4) : partyAmount;
                mpur.Totalpartyamt = partyAmount;
                mpur.Goldamt = totalMetalAmt;
                mpur.Makingvalue = totalMakingAmt;
                mpur.Totalvat = totalTaxAmt;

                mpur.Premiumperc = request.Premiumperc;
                mpur.Premiumamount = request.Premiumamount;
                mpur.Discountperc = request.Discountperc;
                mpur.Discountamount = request.Discountamount;

                _context.Mpurs.Add(mpur);

                await _context.SaveChangesAsync(cancellationToken);
                await _ledgerPostingService.PostMetalPurchaseLedgerAsync(mpur, cancellationToken);
                await transaction.CommitAsync(cancellationToken);

                return new CreateMetalPurchaseResult(nextDocNo, $"{doctype}-{nextDocNo}", partyAmount);
            });
        }
    }
}
