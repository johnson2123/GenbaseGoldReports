using GenbaseGoldReports.Application.Features.Purchases.Commands.CreateMetalPurchase;
using MediatR;

namespace GenbaseGoldReports.Application.Features.Purchases.Commands.UpdateMetalPurchase
{
    public record UpdateMetalPurchaseCommand(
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
        string Fixunfix,
        string Impexptype,
        bool Ishedging,
        string HedgingDocno,
        string Refdocno,
        string Narration,
        decimal Premiumperc,
        decimal Premiumamount,
        decimal Discountperc,
        decimal Discountamount,
        List<CreateMetalPurchaseLineDto> Lines
    ) : IRequest<UpdateMetalPurchaseResult>;
}
