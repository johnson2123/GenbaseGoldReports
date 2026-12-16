using GenbaseGoldReports.Application.Common.Models;
using GenbaseGoldReports.Application.Features.Accounting.Dtos;

namespace GenbaseGoldReports.Application.Features.Accounting.Queries.GetCurrencyReceipts
{
    public record CurrencyReceiptsLedgerResponse(
        PagedResult<CurrencyReceiptListDto> GridData,
        CurrencyReceiptsSummaryKpiDto SummaryKpis
    );
}
