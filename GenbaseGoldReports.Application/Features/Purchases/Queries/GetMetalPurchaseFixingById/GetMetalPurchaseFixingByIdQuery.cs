using MediatR;

namespace GenbaseGoldReports.Application.Features.Purchases.Queries.GetMetalPurchaseFixingById
{
    public record GetMetalPurchaseFixingByIdQuery(int Docno, string? Doctype = "MPF") : IRequest<MetalPurchaseFixingDetailsDto?>;
}
