using MediatR;

namespace GenbaseGoldReports.Application.Features.Purchases.Queries.GetMetalPurchaseById
{
    public record GetMetalPurchaseByIdQuery(int Docno, string? Doctype = "MPU") : IRequest<MetalPurchaseDetailsDto?>;
}
