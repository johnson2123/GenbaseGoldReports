namespace GenbaseGoldReports.Application.Features.Accounting.Queries.GetCurrencyReceipts
{
    public record CurrencyReceiptsSummaryKpiDto(
        int TotalVouchersCount,
        decimal TotalCollectedAmount,
        decimal TotalVatAmount,
        decimal TotalGrossAmount
    );
}
