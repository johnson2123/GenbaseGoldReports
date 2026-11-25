using GenbaseGoldReports.Application.Features.Purchases.Commands.CreateMetalPurchaseFixing;
using MediatR;

namespace GenbaseGoldReports.Application.Features.Purchases.Commands.UpdateMetalPurchaseFixing
{
    public record UpdateMetalPurchaseFixingCommand(
        string Brncode,
        string Divcode,
        string Doctype,
        int Docno,
        DateTime Docdate,
        string Partycode,
        string Partyname,
        string Partytrn,
        string Addr1,
        string Sman,
        string Ratetype,
        decimal Gozrate,
        decimal Usdrate,
        string Curr,
        decimal Currrate,
        string Impexptype,
        bool Ishedging,
        int HedgingDocno,
        string Refdocno,
        string Narration,
        decimal Premiumperc,
        decimal Premiumamount,
        decimal Discountperc,
        decimal Discountamount,
        List<CreateMetalPurchaseFixingLineDto> Lines
    ) : IRequest<UpdateMetalPurchaseFixingResult>;
}
