namespace GenbaseGoldReports.Application.Features.Purchases.Queries.GetMetalPurchaseFixingLedger
{
    public record MetalPurchaseFixingSummaryKpiDto(
        int TotalInvoicesCount,
        decimal TotalFixedPureWeight,
        decimal TotalMetalPayable
    );
}
