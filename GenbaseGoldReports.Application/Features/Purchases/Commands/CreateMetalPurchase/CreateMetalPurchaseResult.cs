namespace GenbaseGoldReports.Application.Features.Purchases.Commands.CreateMetalPurchase
{
    public record CreateMetalPurchaseResult(
        int Docno,
        string DocumentNumber,
        decimal Partyamount
    );
}
