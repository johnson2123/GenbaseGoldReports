using MediatR;

namespace GenbaseGoldReports.Application.Features.Sales.Queries.GetMetalSalesFixingById
{
    public record GetMetalSalesFixingByIdQuery(int Docno, string? Doctype = "MSF") : IRequest<MetalSalesFixingDetailsDto?>;
}
