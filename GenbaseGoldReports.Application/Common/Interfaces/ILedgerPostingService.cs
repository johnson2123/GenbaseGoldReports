using GenbaseGoldReports.Domain.Entities.Accounting;
using GenbaseGoldReports.Domain.Entities.Purchases;
using GenbaseGoldReports.Domain.Entities.Sales;

namespace GenbaseGoldReports.Application.Common.Interfaces
{
    public interface ILedgerPostingService
    {
        Task PostMetalSaleLedgerAsync(Msal msal, CancellationToken cancellationToken = default);
        Task PostMetalSaleFixingLedgerAsync(Msaf msaf, CancellationToken cancellationToken = default);
        Task PostMetalPurchaseLedgerAsync(Mpur mpur, CancellationToken cancellationToken = default);
        Task PostMetalPurchaseFixingLedgerAsync(Mpuf mpuf, CancellationToken cancellationToken = default);
        Task PostCurrencyReceiptLedgerAsync(Crc crc, IEnumerable<Crcdet> details, CancellationToken cancellationToken = default);
        Task PostCurrencyPaymentLedgerAsync(Cpy cpy, IEnumerable<Cpydet> details, CancellationToken cancellationToken = default);
        Task PostJournalLedgerAsync(Journal journal, IEnumerable<Journaldet> details, CancellationToken cancellationToken = default);
    }
}
