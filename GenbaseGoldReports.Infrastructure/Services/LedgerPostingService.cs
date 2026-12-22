using Dapper;
using GenbaseGoldReports.Application.Common.Interfaces;
using GenbaseGoldReports.Domain.Entities.Accounting;
using GenbaseGoldReports.Domain.Entities.Purchases;
using GenbaseGoldReports.Domain.Entities.Sales;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using System.Data;
using System.Data.Common;

namespace GenbaseGoldReports.Infrastructure.Services
{
    public class LedgerPostingService : ILedgerPostingService
    {
        private const string PremiumAccode = "13581";
        private const string DiscountAccode = "13582";

        private readonly IApplicationDbContext _context;

        public LedgerPostingService(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task PostMetalSaleLedgerAsync(Msal msal, CancellationToken cancellationToken = default)
        {
            var (conn, tx) = await GetConnectionAndTransactionAsync(cancellationToken);
            var gold = await GetLccAccountsAsync(conn, tx, "GOLD", "10003", "10009", "10011", "13191", "14246", cancellationToken);
            var mkg = await GetLccAccountsAsync(conn, tx, "GMKG", "14207", "10010", "13698", "14147", "14148", cancellationToken);

            bool isFixed = IsFixed(msal.Fixunfix);
            var rows = new List<Ledgertran>();

            decimal mtlAmt = msal.Totalmtlamt;
            decimal pureQty = msal.Totpuqty;
            decimal mkgAmt = msal.Totmkgamt;
            decimal mkgTax = msal.Mkgtaxamt ?? 0m;
            decimal mtlTax = msal.Mtltaxamt ?? 0m;
            decimal discAmt = msal.Discountamount;
            decimal premAmt = msal.Premiumamount;
            decimal rate = msal.Currrate > 0m ? msal.Currrate : 1m;
            string curr = string.IsNullOrWhiteSpace(msal.Curr) ? "AED" : msal.Curr;
            string narration = msal.Hnarration ?? msal.Narration ?? string.Empty;

            if (isFixed)
            {
                rows.Add(CreateRow(msal.Brncode, msal.Doctype, msal.Docno, msal.Docdate, msal.Stimestamp, msal.Loccode, msal.Usercode,
                    gold.Sal, msal.Partycode, mtlAmt, -pureQty, curr, rate, narration));
                rows.Add(CreateRow(msal.Brncode, msal.Doctype, msal.Docno, msal.Docdate, msal.Stimestamp, msal.Loccode, msal.Usercode,
                    gold.Soh, msal.Partycode, 0m, pureQty, curr, rate, narration));
                rows.Add(CreateRow(msal.Brncode, msal.Doctype, msal.Docno, msal.Docdate, msal.Stimestamp, msal.Loccode, msal.Usercode,
                    msal.Partycode, gold.Sal, -mtlAmt, 0m, curr, rate, narration));
            }
            else
            {
                rows.Add(CreateRow(msal.Brncode, msal.Doctype, msal.Docno, msal.Docdate, msal.Stimestamp, msal.Loccode, msal.Usercode,
                    gold.Soh, msal.Partycode, 0m, pureQty, curr, rate, narration));
                rows.Add(CreateRow(msal.Brncode, msal.Doctype, msal.Docno, msal.Docdate, msal.Stimestamp, msal.Loccode, msal.Usercode,
                    msal.Partycode, gold.Sal, 0m, -pureQty, curr, rate, narration));
            }

            if (mkgAmt > 0m)
            {
                rows.Add(CreateRow(msal.Brncode, msal.Doctype, msal.Docno, msal.Docdate, msal.Stimestamp, msal.Loccode, msal.Usercode,
                    mkg.Sal, msal.Partycode, mkgAmt, 0m, curr, rate, narration));
                rows.Add(CreateRow(msal.Brncode, msal.Doctype, msal.Docno, msal.Docdate, msal.Stimestamp, msal.Loccode, msal.Usercode,
                    msal.Partycode, mkg.Sal, -mkgAmt, 0m, curr, rate, narration));
            }

            if (mkgTax > 0m)
            {
                rows.Add(CreateRow(msal.Brncode, msal.Doctype, msal.Docno, msal.Docdate, msal.Stimestamp, msal.Loccode, msal.Usercode,
                    mkg.Saltax, msal.Partycode, mkgTax, 0m, curr, rate, narration));
                rows.Add(CreateRow(msal.Brncode, msal.Doctype, msal.Docno, msal.Docdate, msal.Stimestamp, msal.Loccode, msal.Usercode,
                    msal.Partycode, mkg.Saltax, -mkgTax, 0m, curr, rate, narration));
            }

            if (isFixed && mtlTax > 0m)
            {
                rows.Add(CreateRow(msal.Brncode, msal.Doctype, msal.Docno, msal.Docdate, msal.Stimestamp, msal.Loccode, msal.Usercode,
                    gold.Saltax, msal.Partycode, mtlTax, 0m, curr, rate, narration));
                rows.Add(CreateRow(msal.Brncode, msal.Doctype, msal.Docno, msal.Docdate, msal.Stimestamp, msal.Loccode, msal.Usercode,
                    msal.Partycode, gold.Saltax, -mtlTax, 0m, curr, rate, narration));
            }

            if (discAmt > 0m)
            {
                rows.Add(CreateRow(msal.Brncode, msal.Doctype, msal.Docno, msal.Docdate, msal.Stimestamp, msal.Loccode, msal.Usercode,
                    DiscountAccode, msal.Partycode, -discAmt, 0m, curr, rate, narration, slno: 2));
                rows.Add(CreateRow(msal.Brncode, msal.Doctype, msal.Docno, msal.Docdate, msal.Stimestamp, msal.Loccode, msal.Usercode,
                    msal.Partycode, DiscountAccode, discAmt, 0m, curr, rate, narration, slno: 2));
            }

            if (premAmt > 0m)
            {
                rows.Add(CreateRow(msal.Brncode, msal.Doctype, msal.Docno, msal.Docdate, msal.Stimestamp, msal.Loccode, msal.Usercode,
                    PremiumAccode, msal.Partycode, premAmt, 0m, curr, rate, narration, slno: 2));
                rows.Add(CreateRow(msal.Brncode, msal.Doctype, msal.Docno, msal.Docdate, msal.Stimestamp, msal.Loccode, msal.Usercode,
                    msal.Partycode, PremiumAccode, -premAmt, 0m, curr, rate, narration, slno: 2));
            }

            await ReplaceLedgerRowsAsync(conn, tx, msal.Brncode, msal.Doctype, msal.Docno, rows, cancellationToken);
        }

        public async Task PostMetalSaleFixingLedgerAsync(Msaf msaf, CancellationToken cancellationToken = default)
        {
            var (conn, tx) = await GetConnectionAndTransactionAsync(cancellationToken);
            var gold = await GetLccAccountsAsync(conn, tx, "GOLD", "10003", "10009", "10011", "13191", "14246", cancellationToken);

            var rows = new List<Ledgertran>();
            decimal mtlAmt = msaf.Totalmtlamt ?? 0m;
            decimal pureQty = msaf.Totpuqty ?? 0m;
            decimal mtlTax = msaf.Mtltaxamt ?? 0m;
            decimal discAmt = msaf.Discountamount ?? 0m;
            decimal premAmt = msaf.Premiumamount ?? 0m;
            decimal rate = (msaf.Currrate ?? 0m) > 0m ? msaf.Currrate!.Value : 1m;
            string curr = string.IsNullOrWhiteSpace(msaf.Curr) ? "AED" : msaf.Curr;
            string narration = msaf.Hnarration ?? msaf.Narration ?? string.Empty;

            rows.Add(CreateRow(msaf.Brncode, msaf.Doctype, msaf.Docno, msaf.Docdate, msaf.Stimestamp, msaf.Loccode, msaf.Usercode,
                gold.Sal, msaf.Partycode, mtlAmt, -pureQty, curr, rate, narration, slno3: 1));
            rows.Add(CreateRow(msaf.Brncode, msaf.Doctype, msaf.Docno, msaf.Docdate, msaf.Stimestamp, msaf.Loccode, msaf.Usercode,
                msaf.Partycode, gold.Sal, -mtlAmt, pureQty, curr, rate, narration, slno3: 2));

            if (mtlTax > 0m)
            {
                rows.Add(CreateRow(msaf.Brncode, msaf.Doctype, msaf.Docno, msaf.Docdate, msaf.Stimestamp, msaf.Loccode, msaf.Usercode,
                    gold.Saltax, msaf.Partycode, mtlTax, 0m, curr, rate, narration));
                rows.Add(CreateRow(msaf.Brncode, msaf.Doctype, msaf.Docno, msaf.Docdate, msaf.Stimestamp, msaf.Loccode, msaf.Usercode,
                    msaf.Partycode, gold.Saltax, -mtlTax, 0m, curr, rate, narration));
            }

            if (discAmt > 0m)
            {
                rows.Add(CreateRow(msaf.Brncode, msaf.Doctype, msaf.Docno, msaf.Docdate, msaf.Stimestamp, msaf.Loccode, msaf.Usercode,
                    DiscountAccode, msaf.Partycode, -discAmt, 0m, curr, rate, narration, slno: 2));
                rows.Add(CreateRow(msaf.Brncode, msaf.Doctype, msaf.Docno, msaf.Docdate, msaf.Stimestamp, msaf.Loccode, msaf.Usercode,
                    msaf.Partycode, DiscountAccode, discAmt, 0m, curr, rate, narration, slno: 2));
            }

            if (premAmt > 0m)
            {
                rows.Add(CreateRow(msaf.Brncode, msaf.Doctype, msaf.Docno, msaf.Docdate, msaf.Stimestamp, msaf.Loccode, msaf.Usercode,
                    PremiumAccode, msaf.Partycode, premAmt, 0m, curr, rate, narration, slno: 2));
                rows.Add(CreateRow(msaf.Brncode, msaf.Doctype, msaf.Docno, msaf.Docdate, msaf.Stimestamp, msaf.Loccode, msaf.Usercode,
                    msaf.Partycode, PremiumAccode, -premAmt, 0m, curr, rate, narration, slno: 2));
            }

            await ReplaceLedgerRowsAsync(conn, tx, msaf.Brncode, msaf.Doctype, msaf.Docno, rows, cancellationToken);
        }

        public async Task PostMetalPurchaseLedgerAsync(Mpur mpur, CancellationToken cancellationToken = default)
        {
            var (conn, tx) = await GetConnectionAndTransactionAsync(cancellationToken);
            var gold = await GetLccAccountsAsync(conn, tx, "GOLD", "10003", "10009", "10011", "13191", "14246", cancellationToken);
            var mkg = await GetLccAccountsAsync(conn, tx, "GMKG", "14207", "10010", "13698", "14147", "14148", cancellationToken);

            bool isFixed = IsFixed(mpur.Fixunfix);
            var rows = new List<Ledgertran>();

            decimal mtlAmt = mpur.Totalmtlamt;
            decimal pureQty = mpur.Totpuqty;
            decimal mkgAmt = mpur.Totmkgamt;
            decimal mkgTax = mpur.Mkgtaxamt;
            decimal mtlTax = mpur.Mtltaxamt;
            decimal discAmt = mpur.Discountamount;
            decimal premAmt = mpur.Premiumamount;
            decimal rate = mpur.Currrate > 0m ? mpur.Currrate : 1m;
            string curr = string.IsNullOrWhiteSpace(mpur.Curr) ? "AED" : mpur.Curr;
            string narration = mpur.Hnarration ?? mpur.Narration ?? string.Empty;

            if (isFixed)
            {
                rows.Add(CreateRow(mpur.Brncode, mpur.Doctype, mpur.Docno, mpur.Docdate, mpur.Stimestamp, mpur.Loccode, mpur.Usercode,
                    gold.Pur, mpur.Partycode, -mtlAmt, pureQty, curr, rate, narration));
                rows.Add(CreateRow(mpur.Brncode, mpur.Doctype, mpur.Docno, mpur.Docdate, mpur.Stimestamp, mpur.Loccode, mpur.Usercode,
                    gold.Soh, mpur.Partycode, 0m, -pureQty, curr, rate, narration));
                rows.Add(CreateRow(mpur.Brncode, mpur.Doctype, mpur.Docno, mpur.Docdate, mpur.Stimestamp, mpur.Loccode, mpur.Usercode,
                    mpur.Partycode, gold.Pur, mtlAmt, 0m, curr, rate, narration));
            }
            else
            {
                rows.Add(CreateRow(mpur.Brncode, mpur.Doctype, mpur.Docno, mpur.Docdate, mpur.Stimestamp, mpur.Loccode, mpur.Usercode,
                    gold.Soh, mpur.Partycode, 0m, -pureQty, curr, rate, narration));
                rows.Add(CreateRow(mpur.Brncode, mpur.Doctype, mpur.Docno, mpur.Docdate, mpur.Stimestamp, mpur.Loccode, mpur.Usercode,
                    mpur.Partycode, gold.Pur, 0m, pureQty, curr, rate, narration));
            }

            if (mkgAmt > 0m)
            {
                rows.Add(CreateRow(mpur.Brncode, mpur.Doctype, mpur.Docno, mpur.Docdate, mpur.Stimestamp, mpur.Loccode, mpur.Usercode,
                    mkg.Pur, mpur.Partycode, -mkgAmt, 0m, curr, rate, narration));
                rows.Add(CreateRow(mpur.Brncode, mpur.Doctype, mpur.Docno, mpur.Docdate, mpur.Stimestamp, mpur.Loccode, mpur.Usercode,
                    mpur.Partycode, mkg.Pur, mkgAmt, 0m, curr, rate, narration));
            }

            if (mkgTax > 0m)
            {
                rows.Add(CreateRow(mpur.Brncode, mpur.Doctype, mpur.Docno, mpur.Docdate, mpur.Stimestamp, mpur.Loccode, mpur.Usercode,
                    mkg.Purtax, mpur.Partycode, -mkgTax, 0m, curr, rate, narration));
                rows.Add(CreateRow(mpur.Brncode, mpur.Doctype, mpur.Docno, mpur.Docdate, mpur.Stimestamp, mpur.Loccode, mpur.Usercode,
                    mpur.Partycode, mkg.Purtax, mkgTax, 0m, curr, rate, narration));
            }

            if (isFixed && mtlTax > 0m)
            {
                rows.Add(CreateRow(mpur.Brncode, mpur.Doctype, mpur.Docno, mpur.Docdate, mpur.Stimestamp, mpur.Loccode, mpur.Usercode,
                    gold.Purtax, mpur.Partycode, -mtlTax, 0m, curr, rate, narration));
                rows.Add(CreateRow(mpur.Brncode, mpur.Doctype, mpur.Docno, mpur.Docdate, mpur.Stimestamp, mpur.Loccode, mpur.Usercode,
                    mpur.Partycode, gold.Purtax, mtlTax, 0m, curr, rate, narration));
            }

            if (premAmt > 0m)
            {
                rows.Add(CreateRow(mpur.Brncode, mpur.Doctype, mpur.Docno, mpur.Docdate, mpur.Stimestamp, mpur.Loccode, mpur.Usercode,
                    PremiumAccode, mpur.Partycode, -premAmt, 0m, curr, rate, narration));
                rows.Add(CreateRow(mpur.Brncode, mpur.Doctype, mpur.Docno, mpur.Docdate, mpur.Stimestamp, mpur.Loccode, mpur.Usercode,
                    mpur.Partycode, PremiumAccode, premAmt, 0m, curr, rate, narration));
            }

            if (discAmt > 0m)
            {
                rows.Add(CreateRow(mpur.Brncode, mpur.Doctype, mpur.Docno, mpur.Docdate, mpur.Stimestamp, mpur.Loccode, mpur.Usercode,
                    DiscountAccode, mpur.Partycode, discAmt, 0m, curr, rate, narration, slno: 2));
                rows.Add(CreateRow(mpur.Brncode, mpur.Doctype, mpur.Docno, mpur.Docdate, mpur.Stimestamp, mpur.Loccode, mpur.Usercode,
                    mpur.Partycode, DiscountAccode, -discAmt, 0m, curr, rate, narration, slno: 2));
            }

            await ReplaceLedgerRowsAsync(conn, tx, mpur.Brncode, mpur.Doctype, mpur.Docno, rows, cancellationToken);
        }

        public async Task PostMetalPurchaseFixingLedgerAsync(Mpuf mpuf, CancellationToken cancellationToken = default)
        {
            var (conn, tx) = await GetConnectionAndTransactionAsync(cancellationToken);
            var gold = await GetLccAccountsAsync(conn, tx, "GOLD", "10003", "10009", "10011", "13191", "14246", cancellationToken);

            var rows = new List<Ledgertran>();
            decimal mtlAmt = mpuf.Totalmtlamt;
            decimal pureQty = mpuf.Totpuqty;
            decimal mtlTax = mpuf.Mtltaxamt;
            decimal discAmt = mpuf.Discountamount;
            decimal premAmt = mpuf.Premiumamount;
            decimal rate = mpuf.Currrate > 0m ? mpuf.Currrate : 1m;
            string curr = string.IsNullOrWhiteSpace(mpuf.Curr) ? "AED" : mpuf.Curr;
            string narration = mpuf.Hnarration ?? mpuf.Narration ?? string.Empty;

            rows.Add(CreateRow(mpuf.Brncode, mpuf.Doctype, mpuf.Docno, mpuf.Docdate, mpuf.Stimestamp, mpuf.Loccode, mpuf.Usercode,
                gold.Pur, mpuf.Partycode, -mtlAmt, pureQty, curr, rate, narration, slno3: 1));
            rows.Add(CreateRow(mpuf.Brncode, mpuf.Doctype, mpuf.Docno, mpuf.Docdate, mpuf.Stimestamp, mpuf.Loccode, mpuf.Usercode,
                mpuf.Partycode, gold.Pur, mtlAmt, -pureQty, curr, rate, narration, slno3: 2));

            if (mtlTax > 0m)
            {
                rows.Add(CreateRow(mpuf.Brncode, mpuf.Doctype, mpuf.Docno, mpuf.Docdate, mpuf.Stimestamp, mpuf.Loccode, mpuf.Usercode,
                    gold.Purtax, mpuf.Partycode, -mtlTax, 0m, curr, rate, narration));
                rows.Add(CreateRow(mpuf.Brncode, mpuf.Doctype, mpuf.Docno, mpuf.Docdate, mpuf.Stimestamp, mpuf.Loccode, mpuf.Usercode,
                    mpuf.Partycode, gold.Purtax, mtlTax, 0m, curr, rate, narration));
            }

            if (premAmt > 0m)
            {
                rows.Add(CreateRow(mpuf.Brncode, mpuf.Doctype, mpuf.Docno, mpuf.Docdate, mpuf.Stimestamp, mpuf.Loccode, mpuf.Usercode,
                    PremiumAccode, mpuf.Partycode, -premAmt, 0m, curr, rate, narration));
                rows.Add(CreateRow(mpuf.Brncode, mpuf.Doctype, mpuf.Docno, mpuf.Docdate, mpuf.Stimestamp, mpuf.Loccode, mpuf.Usercode,
                    mpuf.Partycode, PremiumAccode, premAmt, 0m, curr, rate, narration));
            }

            if (discAmt > 0m)
            {
                rows.Add(CreateRow(mpuf.Brncode, mpuf.Doctype, mpuf.Docno, mpuf.Docdate, mpuf.Stimestamp, mpuf.Loccode, mpuf.Usercode,
                    DiscountAccode, mpuf.Partycode, discAmt, 0m, curr, rate, narration, slno: 2));
                rows.Add(CreateRow(mpuf.Brncode, mpuf.Doctype, mpuf.Docno, mpuf.Docdate, mpuf.Stimestamp, mpuf.Loccode, mpuf.Usercode,
                    mpuf.Partycode, DiscountAccode, -discAmt, 0m, curr, rate, narration, slno: 2));
            }

            await ReplaceLedgerRowsAsync(conn, tx, mpuf.Brncode, mpuf.Doctype, mpuf.Docno, rows, cancellationToken);
        }

        public async Task PostCurrencyReceiptLedgerAsync(Crc crc, IEnumerable<Crcdet> details, CancellationToken cancellationToken = default)
        {
            var (conn, tx) = await GetConnectionAndTransactionAsync(cancellationToken);
            string inputTaxAccode = await GetInputTaxAccodeAsync(conn, tx, cancellationToken);

            var rows = new List<Ledgertran>();
            int docno = crc.Docno;
            decimal rate = (crc.Currrate ?? 0m) > 0m ? crc.Currrate!.Value : 1m;
            string curr = string.IsNullOrWhiteSpace(crc.Currcode) ? "AED" : crc.Currcode;
            string narration = crc.Hnarration ?? string.Empty;

            foreach (var det in details)
            {
                decimal lineAmt = det.Lcamount ?? det.Totalamt ?? 0m;
                decimal taxAmt = det.Taxamt ?? 0m;
                decimal totalAmt = lineAmt + taxAmt;
                if (totalAmt <= 0m) continue;

                string lineAccode = det.Accode ?? string.Empty;
                string partyCode = crc.Partycode ?? string.Empty;
                string lineNarr = string.IsNullOrWhiteSpace(det.Lnarration) ? narration : det.Lnarration;
                int slno = det.Slno;

                if (lineAmt > 0m)
                {
                    rows.Add(CreateRow(crc.Brncode, crc.Doctype, docno, crc.Docdate, crc.Stimestamp, crc.Loccode, crc.Usercode,
                        lineAccode, partyCode, -lineAmt, 0m, curr, rate, lineNarr, slno: slno));
                }

                if (taxAmt > 0m)
                {
                    rows.Add(CreateRow(crc.Brncode, crc.Doctype, docno, crc.Docdate, crc.Stimestamp, crc.Loccode, crc.Usercode,
                        inputTaxAccode, partyCode, -taxAmt, 0m, curr, rate, lineNarr, slno: slno));
                }

                rows.Add(CreateRow(crc.Brncode, crc.Doctype, docno, crc.Docdate, crc.Stimestamp, crc.Loccode, crc.Usercode,
                    partyCode, lineAccode, totalAmt, 0m, curr, rate, lineNarr, slno: slno));
            }

            await ReplaceLedgerRowsAsync(conn, tx, crc.Brncode, crc.Doctype, docno, rows, cancellationToken);
        }

        public async Task PostCurrencyPaymentLedgerAsync(Cpy cpy, IEnumerable<Cpydet> details, CancellationToken cancellationToken = default)
        {
            var (conn, tx) = await GetConnectionAndTransactionAsync(cancellationToken);
            string outputTaxAccode = await GetOutputTaxAccodeAsync(conn, tx, cancellationToken);

            var rows = new List<Ledgertran>();
            int docno = cpy.Docno;
            decimal rate = (cpy.Currrate ?? 0m) > 0m ? cpy.Currrate!.Value : 1m;
            string curr = string.IsNullOrWhiteSpace(cpy.Currcode) ? "AED" : cpy.Currcode;
            string narration = cpy.Hnarration ?? string.Empty;

            foreach (var det in details)
            {
                decimal lineAmt = det.Lcamount ?? det.Totalamt ?? 0m;
                decimal taxAmt = det.Taxamt ?? 0m;
                decimal totalAmt = lineAmt + taxAmt;
                if (totalAmt <= 0m) continue;

                string lineAccode = det.Accode ?? string.Empty;
                string partyCode = cpy.Partycode ?? string.Empty;
                string lineNarr = string.IsNullOrWhiteSpace(det.Lnarration) ? narration : det.Lnarration;
                int slno = det.Slno;

                rows.Add(CreateRow(cpy.Brncode, cpy.Doctype, docno, cpy.Docdate, cpy.Stimestamp, cpy.Loccode, cpy.Usercode,
                    partyCode, lineAccode, -totalAmt, 0m, curr, rate, lineNarr, slno: slno));

                if (lineAmt > 0m)
                {
                    rows.Add(CreateRow(cpy.Brncode, cpy.Doctype, docno, cpy.Docdate, cpy.Stimestamp, cpy.Loccode, cpy.Usercode,
                        lineAccode, partyCode, lineAmt, 0m, curr, rate, lineNarr, slno: slno));
                }

                if (taxAmt > 0m)
                {
                    rows.Add(CreateRow(cpy.Brncode, cpy.Doctype, docno, cpy.Docdate, cpy.Stimestamp, cpy.Loccode, cpy.Usercode,
                        outputTaxAccode, partyCode, taxAmt, 0m, curr, rate, lineNarr, slno: slno));
                }
            }

            await ReplaceLedgerRowsAsync(conn, tx, cpy.Brncode, cpy.Doctype, docno, rows, cancellationToken);
        }

        public async Task PostJournalLedgerAsync(Journal journal, IEnumerable<Journaldet> details, CancellationToken cancellationToken = default)
        {
            var (conn, tx) = await GetConnectionAndTransactionAsync(cancellationToken);

            var detailList = details.ToList();
            if (detailList.Count == 0) return;

            var rows = new List<Ledgertran>();
            int docno = journal.Docno;
            string curr = string.IsNullOrWhiteSpace(journal.Currcode) ? "AED" : journal.Currcode;
            string defaultNarration = journal.Hnarration ?? string.Empty;

            // Resolve opposing counterparty for 2-line vouchers; fallback to first opposite line for compound entries
            string firstDrAccode = detailList.FirstOrDefault(d => string.Equals(d.Drcr, "Dr", StringComparison.OrdinalIgnoreCase))?.Accode ?? string.Empty;
            string firstCrAccode = detailList.FirstOrDefault(d => string.Equals(d.Drcr, "Cr", StringComparison.OrdinalIgnoreCase))?.Accode ?? string.Empty;

            foreach (var det in detailList)
            {
                bool isDebit = string.Equals(det.Drcr, "Dr", StringComparison.OrdinalIgnoreCase);
                bool isMetalDebit = string.Equals(det.Mdrcr, "Dr", StringComparison.OrdinalIgnoreCase);

                decimal lineRate = det.Currrate > 0m ? det.Currrate : (journal.Currrate > 0m ? journal.Currrate : 1m);
                decimal netLc = det.Lctotalamt > 0m ? det.Lctotalamt : (det.Lcamount + det.Taxamt);

                // Monetary sign convention: Debit = Negative (-), Credit = Positive (+)
                decimal signedLcAmount = isDebit ? -Math.Abs(netLc) : Math.Abs(netLc);

                // Metal weight sign convention: Debit = Negative (-), Credit = Positive (+)
                decimal signedPureQty = det.Puqty != 0m
                    ? (isMetalDebit ? -Math.Abs(det.Puqty) : Math.Abs(det.Puqty))
                    : 0m;

                string counterAccount = !string.IsNullOrWhiteSpace(det.Partycode) && det.Partycode != "0"
                    ? det.Partycode
                    : (isDebit ? firstCrAccode : firstDrAccode);

                string lineNarr = !string.IsNullOrWhiteSpace(det.Lnarration) ? det.Lnarration : defaultNarration;
                string lineCurr = !string.IsNullOrWhiteSpace(det.Currcode) ? det.Currcode : curr;

                rows.Add(CreateRow(
                    journal.Brncode,
                    journal.Doctype,
                    docno,
                    journal.Docdate,
                    journal.Stimestamp,
                    journal.Loccode,
                    journal.Usercode,
                    det.Accode,
                    counterAccount,
                    signedLcAmount,
                    signedPureQty,
                    lineCurr,
                    lineRate,
                    lineNarr,
                    slno: det.Slno));
            }

            // Zero-net balance validation guard clauses
            decimal netLcSum = rows.Sum(r => r.Lcamount ?? 0m);
            decimal netMtlSum = rows.Sum(r => r.Mtlqty ?? 0m);

            if (Math.Abs(netLcSum) > 0.01m)
            {
                throw new InvalidOperationException($"Journal Voucher #{docno} currency entries are not balanced. Difference: {netLcSum:F2}");
            }

            if (Math.Abs(netMtlSum) > 0.001m)
            {
                throw new InvalidOperationException($"Journal Voucher #{docno} metal entries are not balanced. Difference: {netMtlSum:F4}");
            }

            await ReplaceLedgerRowsAsync(conn, tx, journal.Brncode, journal.Doctype, docno, rows, cancellationToken);
        }

        private static async Task<string> GetOutputTaxAccodeAsync(IDbConnection conn, IDbTransaction? tx, CancellationToken ct)
        {
            const string sql = "SELECT TOP 1 CAST(outputtaxaccode AS varchar(6)) FROM configmst";
            var code = await conn.QueryFirstOrDefaultAsync<string?>(new CommandDefinition(sql, transaction: tx, cancellationToken: ct));
            return string.IsNullOrWhiteSpace(code) || code == "0" ? "13192" : code.Trim();
        }

        private static async Task<string> GetInputTaxAccodeAsync(IDbConnection conn, IDbTransaction? tx, CancellationToken ct)
        {
            const string sql = "SELECT TOP 1 CAST(inputtaxaccode AS varchar(6)) FROM configmst";
            var code = await conn.QueryFirstOrDefaultAsync<string?>(new CommandDefinition(sql, transaction: tx, cancellationToken: ct));
            return string.IsNullOrWhiteSpace(code) || code == "0" ? "13191" : code.Trim();
        }

        private async Task<(IDbConnection Conn, IDbTransaction? Tx)> GetConnectionAndTransactionAsync(CancellationToken ct)
        {
            var conn = _context.Database.GetDbConnection();
            if (conn.State != ConnectionState.Open)
            {
                await conn.OpenAsync(ct);
            }
            var tx = (_context.Database.CurrentTransaction as IInfrastructure<DbTransaction>)?.Instance;
            return (conn, tx);
        }

        private static bool IsFixed(string? fixunfix) =>
            string.Equals(fixunfix, "FIX", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(fixunfix, "FIXED", StringComparison.OrdinalIgnoreCase);

        private static async Task<LccAccounts> GetLccAccountsAsync(
            IDbConnection conn,
            IDbTransaction? tx,
            string code,
            string fallbackSoh,
            string fallbackPur,
            string fallbackSal,
            string fallbackPurtax,
            string fallbackSaltax,
            CancellationToken ct)
        {
            const string sql = """
            SELECT TOP 1
                CAST(soh AS varchar(6)) AS Soh,
                CAST(pur AS varchar(6)) AS Pur,
                CAST(sal AS varchar(6)) AS Sal,
                CAST(purtax AS varchar(6)) AS Purtax,
                CAST(saltax AS varchar(6)) AS Saltax
            FROM lccmst
            WHERE code = @Code
            """;

            var row = await conn.QueryFirstOrDefaultAsync<LccAccounts>(
                new CommandDefinition(sql, new { Code = code }, transaction: tx, cancellationToken: ct));

            return new LccAccounts
            {
                Soh = string.IsNullOrWhiteSpace(row?.Soh) || row.Soh == "0" ? fallbackSoh : row.Soh,
                Pur = string.IsNullOrWhiteSpace(row?.Pur) || row.Pur == "0" ? fallbackPur : row.Pur,
                Sal = string.IsNullOrWhiteSpace(row?.Sal) || row.Sal == "0" ? fallbackSal : row.Sal,
                Purtax = string.IsNullOrWhiteSpace(row?.Purtax) || row.Purtax == "0" ? fallbackPurtax : row.Purtax,
                Saltax = string.IsNullOrWhiteSpace(row?.Saltax) || row.Saltax == "0" ? fallbackSaltax : row.Saltax
            };
        }

        private static Ledgertran CreateRow(
            string? brncode,
            string? doctype,
            int docno,
            DateTime? docdate,
            string? stimestamp,
            string? loccode,
            string? usercode,
            string? accode,
            string? refaccode,
            decimal lcamount,
            decimal mtlqty,
            string curr,
            decimal currrate,
            string narration,
            int slno = 0,
            int slno3 = 0)
        {
            decimal fcAmount = currrate > 0m ? Math.Round(lcamount / currrate, 2) : lcamount;
            return new Ledgertran
            {
                Accode = accode ?? string.Empty,
                Lcamount = lcamount,
                Fcamount = fcAmount,
                Docno = docno,
                Brncode = brncode ?? "HO",
                Doctype = doctype ?? string.Empty,
                Draccode = string.Empty,
                Craccode = string.Empty,
                Jclcamount = 0m,
                Jcfcamount = 0m,
                Rclcamount = 0m,
                Rcfcamount = 0m,
                Jccode = string.Empty,
                Rccode = string.Empty,
                Docdate = docdate ?? DateTime.UtcNow.Date,
                Mtlqty = mtlqty,
                Lccurr = curr,
                Fccurr = curr,
                Itemcode = string.Empty,
                Hnarration = narration.Length > 255 ? narration[..255] : narration,
                Mtltype = "G",
                Refaccode = refaccode ?? string.Empty,
                Currrate = currrate,
                Currcode = curr,
                Lcallocated = 0m,
                Lcbalance = 0m,
                Fcallocated = 0m,
                Fcbalance = 0m,
                Jobref = string.Empty,
                Mtlbalance = 0m,
                Mtlallocated = 0m,
                Mainslno = 0,
                Custloccode = string.Empty,
                Slno = slno,
                Stimestamp = stimestamp ?? DateTime.UtcNow.ToString("HH:mm:ss"),
                Timestamp = DateTime.UtcNow,
                Slno3 = slno3,
                Loccode = loccode ?? "L001",
                Usercode = usercode ?? "0"
            };
        }

        private static async Task ReplaceLedgerRowsAsync(
            IDbConnection conn,
            IDbTransaction? tx,
            string? brncode,
            string? doctype,
            int docno,
            List<Ledgertran> rows,
            CancellationToken ct)
        {
            const string deleteSql = """
            DELETE FROM ledgertran
            WHERE brncode = @Brncode AND doctype = @Doctype AND DOCNO = @Docno
            """;

            await conn.ExecuteAsync(new CommandDefinition(
                deleteSql,
                new { Brncode = brncode ?? "HO", Doctype = doctype ?? string.Empty, Docno = docno },
                transaction: tx,
                cancellationToken: ct));

            if (rows.Count == 0) return;

            const string insertSql = """
            INSERT INTO ledgertran (
                accode, lcamount, fcamount, DOCNO, brncode, doctype, draccode, craccode,
                jclcamount, jcfcamount, rclcamount, rcfcamount, jccode, rccode, docdate,
                mtlqty, lccurr, fccurr, itemcode, hnarration, mtltype, refaccode, currrate,
                currcode, lcallocated, lcbalance, fcallocated, fcbalance, jobref, mtlbalance,
                mtlallocated, mainslno, custloccode, slno, stimestamp, timestamp, slno3, loccode, usercode
            ) VALUES (
                @Accode, @Lcamount, @Fcamount, @Docno, @Brncode, @Doctype, @Draccode, @Craccode,
                @Jclcamount, @Jcfcamount, @Rclcamount, @Rcfcamount, @Jccode, @Rccode, @Docdate,
                @Mtlqty, @Lccurr, @Fccurr, @Itemcode, @Hnarration, @Mtltype, @Refaccode, @Currrate,
                @Currcode, @Lcallocated, @Lcbalance, @Fcallocated, @Fcbalance, @Jobref, @Mtlbalance,
                @Mtlallocated, @Mainslno, @Custloccode, @Slno, @Stimestamp, @Timestamp, @Slno3, @Loccode, @Usercode
            )
            """;

            await conn.ExecuteAsync(new CommandDefinition(insertSql, rows, transaction: tx, cancellationToken: ct));
        }

        private sealed class LccAccounts
        {
            public string? Soh { get; init; }
            public string? Pur { get; init; }
            public string? Sal { get; init; }
            public string? Purtax { get; init; }
            public string? Saltax { get; init; }
        }
    }
}
