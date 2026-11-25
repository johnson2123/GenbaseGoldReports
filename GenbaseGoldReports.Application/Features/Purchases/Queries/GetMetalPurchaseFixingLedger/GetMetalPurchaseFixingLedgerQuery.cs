using MediatR;

namespace GenbaseGoldReports.Application.Features.Purchases.Queries.GetMetalPurchaseFixingLedger
{
    public record GetMetalPurchaseFixingLedgerQuery(
        string? Brncode = null,
        string? Divcode = null,
        DateTime? FromDate = null,
        DateTime? ToDate = null,
        string? SearchTerm = null,
        int PageNumber = 1,
        int PageSize = 5
    ) : IRequest<MetalPurchaseFixingLedgerResponse>;
}
