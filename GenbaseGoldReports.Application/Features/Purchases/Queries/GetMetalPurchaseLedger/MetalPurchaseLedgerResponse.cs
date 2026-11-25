using GenbaseGoldReports.Application.Common.Models;

namespace GenbaseGoldReports.Application.Features.Purchases.Queries.GetMetalPurchaseLedger
{
    public record MetalPurchaseLedgerResponse(
        PagedResult<MetalPurchaseLedgerItemDto> Items,
        MetalPurchaseSummaryKpiDto KpiSummary
    );
}
