namespace GenbaseGoldReports.Application.Features.Sales.Queries.GetMetalSalesFixingById
{
    public record MetalSalesFixingDetailLineDto(
        int Slno,
        string? Stkcode,
        string? Stksubcode,
        string? Itemcode,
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
