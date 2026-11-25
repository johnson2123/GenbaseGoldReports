namespace GenbaseGoldReports.Application.Features.Purchases.Commands.CreateMetalPurchaseFixing
{
    public record CreateMetalPurchaseFixingLineDto(
        string Stkcode,
        int Pieces,
        decimal Grqty,
        decimal Apurity,
        decimal Mtltaxrate
    );
}
