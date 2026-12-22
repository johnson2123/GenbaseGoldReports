using GenbaseGoldReports.Application.Common.Models;

namespace GenbaseGoldReports.Application.Features.Accounting.Dtos
{
    public record JournalsLedgerResponse(
        PagedResult<JournalListDto> PagedJournals,
        JournalSummaryKpiDto SummaryKpis
    );
}
