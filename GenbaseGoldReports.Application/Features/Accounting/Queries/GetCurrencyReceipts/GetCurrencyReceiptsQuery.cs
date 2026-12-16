using GenbaseGoldReports.Application.Features.Accounting.Dtos;
using MediatR;

namespace GenbaseGoldReports.Application.Features.Accounting.Queries.GetCurrencyReceipts
{
    public record GetCurrencyReceiptsQuery(
        int PageNumber = 1,
        int PageSize = 25,
        string? Brncode = "HO",
        DateTime? FromDate = null,
        DateTime? ToDate = null,
        string? SearchTerm = null
    ) : IRequest<CurrencyReceiptsLedgerResponse>;
}
