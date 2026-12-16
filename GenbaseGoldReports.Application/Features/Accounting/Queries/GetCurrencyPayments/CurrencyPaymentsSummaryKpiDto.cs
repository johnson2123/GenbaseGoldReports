namespace GenbaseGoldReports.Application.Features.Accounting.Queries.GetCurrencyPayments
{
    public record CurrencyPaymentsSummaryKpiDto(
        int TotalVouchersCount,
        decimal TotalDisbursedAmount,
        decimal TotalVatAmount,
        decimal TotalGrossAmount
    );
}
