namespace GenbaseGoldReports.Application.Features.Purchases.Commands.CreateMetalPurchaseFixing
{
    public record CreateMetalPurchaseFixingResult(
        int Docno,
        string DocumentNumber,
        decimal Partyamount
    );
}
