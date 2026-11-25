namespace GenbaseGoldReports.Application.Features.Purchases.Queries.GetMetalPurchaseFixingById
{
    public record MetalPurchaseFixingDetailLineDto(
        int Slno,
        string Stkcode,
        string Stksubcode,
        string Itemcode,
        int Pieces,
        decimal Grqty,
        decimal Apurity,
        decimal Puqty,
        decimal Mtlrate,
        decimal Mtlamt,
        decimal Mtltaxamt,
        decimal Taxamt,
        decimal Totalamt
    );
}
