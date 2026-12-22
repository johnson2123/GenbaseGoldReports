namespace GenbaseGoldReports.Application.Features.Accounting.Dtos
{
    public record JournalSummaryKpiDto(
        int TotalVouchersCount,
        decimal TotalDebitAmount,
        decimal TotalCreditAmount,
        decimal TotalPureWeight
    );
}
