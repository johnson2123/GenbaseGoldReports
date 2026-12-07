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
    }
}
