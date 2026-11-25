using GenbaseGoldReports.Application.Common.Models;

namespace GenbaseGoldReports.Application.Features.Purchases.Queries.GetMetalPurchaseFixingLedger
{
    public record MetalPurchaseFixingLedgerResponse(
        PagedResult<MetalPurchaseFixingLedgerItemDto> Items,
        MetalPurchaseFixingSummaryKpiDto KpiSummary
    );
}
