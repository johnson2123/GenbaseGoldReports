using MediatR;

namespace GenbaseGoldReports.Application.Features.Purchases.Commands.CreateMetalPurchaseFixing
{
    public record CreateMetalPurchaseFixingCommand(
        string Brncode,
        string Divcode,
        string Doctype,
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
    ) : IRequest<CreateMetalPurchaseFixingResult>;
}
