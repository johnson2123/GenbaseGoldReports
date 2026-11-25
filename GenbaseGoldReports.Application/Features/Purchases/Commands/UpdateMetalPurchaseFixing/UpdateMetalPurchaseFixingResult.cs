namespace GenbaseGoldReports.Application.Features.Purchases.Commands.UpdateMetalPurchaseFixing
{
    public record UpdateMetalPurchaseFixingResult(
        int Docno,
        string DocumentNumber,
        decimal Partyamount
    );
}
