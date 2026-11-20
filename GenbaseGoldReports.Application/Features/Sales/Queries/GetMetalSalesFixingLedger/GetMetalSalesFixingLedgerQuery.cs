using MediatR;

namespace GenbaseGoldReports.Application.Features.Sales.Queries.GetMetalSalesFixingLedger
{
    public record GetMetalSalesFixingLedgerQuery(
        string? Brncode = null,
        string? Divcode = null,
        DateTime? FromDate = null,
        DateTime? ToDate = null,
        string? SearchTerm = null,
        int PageNumber = 1,
        int PageSize = 20
    ) : IRequest<MetalSalesFixingLedgerResponse>;
}
