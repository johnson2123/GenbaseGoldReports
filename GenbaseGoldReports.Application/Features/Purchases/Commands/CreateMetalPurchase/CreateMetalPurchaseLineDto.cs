namespace GenbaseGoldReports.Application.Features.Purchases.Commands.CreateMetalPurchase
{
    public record CreateMetalPurchaseLineDto(
        string Stkcode,
        string Stksubcode,
        int Pieces,
        decimal Grqty,
        decimal Apurity,
        decimal Mkgrate,
        decimal Mkgtaxrate,
        decimal Mtltaxrate
    );
}
