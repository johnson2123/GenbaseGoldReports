using GenbaseGoldReports.Application.Features.Accounting.Dtos;
using MediatR;

namespace GenbaseGoldReports.Application.Features.Accounting.Queries.GetCurrencyReceipts
{
    public record GetCurrencyReceiptsQuery(
        string? Brncode = "HO",
        DateTime? FromDate = null,
        DateTime? ToDate = null,
        string? Search = null
    ) : IRequest<List<CurrencyReceiptListDto>>;
}
