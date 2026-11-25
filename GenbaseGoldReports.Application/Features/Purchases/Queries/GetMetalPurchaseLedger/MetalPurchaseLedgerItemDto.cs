namespace GenbaseGoldReports.Application.Features.Purchases.Queries.GetMetalPurchaseLedger
{
    public record MetalPurchaseLedgerItemDto(
        string Slno,
        string Brncode,
        string Divcode,
        string Doctype,
        int Docno,
        DateTime Docdate,
        string Partycode,
        string Partyname,
        string Fixunfix,
        decimal Totgrqty,
        decimal Totpuqty,
        decimal Totmkgamt,
        decimal Tottaxamt,
        decimal Partyamount,
        string Curr,
        string Refdocno
    );
}
