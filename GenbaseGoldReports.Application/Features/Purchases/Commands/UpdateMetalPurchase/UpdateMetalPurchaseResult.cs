namespace GenbaseGoldReports.Application.Features.Purchases.Commands.UpdateMetalPurchase
{
    public record UpdateMetalPurchaseResult(
        int Docno,
        string DocumentNumber,
        decimal Partyamount
    );
}
