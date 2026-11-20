namespace GenbaseGoldReports.Application.Features.Sales.Queries.GetMetalSalesFixingLedger
{
    public record MetalSalesFixingLedgerItemDto(
        string? Slno,
        string Brncode,
        string Divcode,
        string Doctype,
        int Docno,
        DateTime? Docdate,
        string? Partycode,
        string? Partyname,
        string? Fixunfix,
        decimal? Totgrqty,
        decimal? Totpuqty,
        decimal? Totalmtlamt,
        decimal? Totaltaxamt,
        decimal? Partyamount,
        string? Curr,
        string? Refdocno
    );
}
