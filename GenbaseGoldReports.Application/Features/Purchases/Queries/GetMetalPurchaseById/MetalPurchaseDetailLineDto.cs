namespace GenbaseGoldReports.Application.Features.Purchases.Queries.GetMetalPurchaseById
{
    public record MetalPurchaseDetailLineDto(
        int Slno,
        string Stkcode,
        string Stksubcode,
        int Pieces,
        decimal Grqty,
        decimal Apurity,
        decimal Puqty,
        decimal Mkgrate,
        decimal Mkgamt,
        decimal Mtlrate,
        decimal Mtlamt,
        decimal Mkgtaxamt,
        decimal Mtltaxamt,
        decimal Taxamt,
        decimal Totalamt
    );
}
