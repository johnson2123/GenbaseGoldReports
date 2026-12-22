using GenbaseGoldReports.Application.Features.Accounting.Dtos;
using MediatR;

namespace GenbaseGoldReports.Application.Features.Accounting.Queries.GetJournals
{
    public record GetJournalsQuery(
        string? Brncode = "HO",
        DateTime? FromDate = null,
        DateTime? ToDate = null,
        string? SearchTerm = null,
        int PageNumber = 1,
        int PageSize = 25
    ) : IRequest<JournalsLedgerResponse>;
}
