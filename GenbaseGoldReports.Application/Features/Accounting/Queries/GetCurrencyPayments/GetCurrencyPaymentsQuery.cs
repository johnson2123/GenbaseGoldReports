using GenbaseGoldReports.Application.Features.Accounting.Dtos;
using MediatR;

namespace GenbaseGoldReports.Application.Features.Accounting.Queries.GetCurrencyPayments
{
    public record GetCurrencyPaymentsQuery(
        string? Brncode = "HO",
        DateTime? FromDate = null,
        DateTime? ToDate = null,
        string? Search = null
    ) : IRequest<List<CurrencyPaymentListDto>>;
}
