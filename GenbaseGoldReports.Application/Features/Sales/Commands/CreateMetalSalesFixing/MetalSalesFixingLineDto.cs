namespace GenbaseGoldReports.Application.Features.Sales.Commands.CreateMetalSalesFixing
{
    public record MetalSalesFixingLineDto(
        string Stkcode,
        string? Stksubcode,
        int Pieces,
        decimal Grqty,
        decimal Apurity,
        decimal Mtltaxrate
    );
}
