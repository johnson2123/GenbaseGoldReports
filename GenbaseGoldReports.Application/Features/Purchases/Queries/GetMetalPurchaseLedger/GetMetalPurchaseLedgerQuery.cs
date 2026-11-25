using MediatR;

namespace GenbaseGoldReports.Application.Features.Purchases.Queries.GetMetalPurchaseLedger
{
    public record GetMetalPurchaseLedgerQuery(
        string? Brncode = null,
        string? Divcode = null,
        DateTime? FromDate = null,
        DateTime? ToDate = null,
        string? FixUnfix = null,
        string? SearchTerm = null,
        int PageNumber = 1,
        int PageSize = 5
    ) : IRequest<MetalPurchaseLedgerResponse>;
}
