using GenbaseGoldReports.Application.Common.Models;
using GenbaseGoldReports.Application.Features.Accounting.Dtos;

namespace GenbaseGoldReports.Application.Features.Accounting.Queries.GetCurrencyPayments
{
    public record CurrencyPaymentsLedgerResponse(
        PagedResult<CurrencyPaymentListDto> GridData,
        CurrencyPaymentsSummaryKpiDto SummaryKpis
    );
}
