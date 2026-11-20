using GenbaseGoldReports.Application.Features.Sales.Commands.CreateMetalSalesFixing;
using MediatR;

namespace GenbaseGoldReports.Application.Features.Sales.Commands.UpdateMetalSalesFixing
{
    public record UpdateMetalSalesFixingCommand(
        string Brncode,
        string Divcode,
        string Doctype,
        int Docno,
        DateTime Docdate,
        string Partycode,
        string? Partyname,
        string? Partytrn,
        string? Addr1,
        string? Sman,
        string? Ratetype,
        decimal Gozrate,
        decimal Usdrate,
        string Curr,
        decimal Currrate,
        string? Impexptype,
        bool Ishedging,
        int HedgingDocno,
        string? Refdocno,
        DateTime? Refdocdate,
        string? Narration,
        decimal Premiumperc,
        decimal Premiumamount,
        decimal Discountperc,
        decimal Discountamount,
        List<MetalSalesFixingLineDto> Lines
    ) : IRequest<UpdateMetalSalesFixingResult>;
}
