using GenbaseGoldReports.Application.Common.Models;

namespace GenbaseGoldReports.Application.Features.Sales.Queries.GetMetalSalesFixingLedger
{
    public record MetalSalesFixingLedgerResponse(
        PagedResult<MetalSalesFixingLedgerItemDto> Items,
        MetalSalesFixingSummaryKpiDto Summary
    );
}
