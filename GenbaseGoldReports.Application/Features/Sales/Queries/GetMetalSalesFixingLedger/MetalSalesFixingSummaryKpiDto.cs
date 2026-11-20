namespace GenbaseGoldReports.Application.Features.Sales.Queries.GetMetalSalesFixingLedger
{
    public record MetalSalesFixingSummaryKpiDto(
        int TotalInvoicesCount,
        decimal TotalFixedPureWeight,
        decimal TotalMetalReceivable
    );
}
