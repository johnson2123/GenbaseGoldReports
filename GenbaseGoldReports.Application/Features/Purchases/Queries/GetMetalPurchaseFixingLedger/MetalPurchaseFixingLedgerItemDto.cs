namespace GenbaseGoldReports.Application.Features.Purchases.Queries.GetMetalPurchaseFixingLedger
{
    public record MetalPurchaseFixingLedgerItemDto(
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
        decimal Totalmtlamt,
        decimal Totaltaxamt,
        decimal Partyamount,
        string Curr,
        string Refdocno
    );
}
