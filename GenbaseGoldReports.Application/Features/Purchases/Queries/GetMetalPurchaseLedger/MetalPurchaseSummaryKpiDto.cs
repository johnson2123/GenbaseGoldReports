namespace GenbaseGoldReports.Application.Features.Purchases.Queries.GetMetalPurchaseLedger
{
    public record MetalPurchaseSummaryKpiDto(
        int TotalInvoicesCount,
        decimal TotalPurchasedPureWeight,
        decimal TotalMakingPayable,
        decimal TotalUnfixedGoldExposure
    );
}
