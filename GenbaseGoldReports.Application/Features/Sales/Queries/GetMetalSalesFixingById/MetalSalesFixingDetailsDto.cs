namespace GenbaseGoldReports.Application.Features.Sales.Queries.GetMetalSalesFixingById
{
    public record MetalSalesFixingDetailsDto(
        string Brncode,
        string Divcode,
        string Doctype,
        int Docno,
        DateTime? Docdate,
        string? Stimestamp,
        string? Partycode,
        string? Partyname,
        string? Partytrn,
        string? Addr1,
        string? Sman,
        string? Ratetype,
        decimal Gozrate,
        decimal Usdrate,
        decimal Gramrate,
        string? Curr,
        decimal Currrate,
        string? Fixunfix,
        string? Impexptype,
        decimal Totgrqty,
        decimal Totpuqty,
        decimal Totalmtlamt,
        decimal Totaltaxamt,
        decimal Mtltaxamt,
        decimal Totgrossamt,
        decimal Partyamount,
        decimal Premiumperc,
        decimal Premiumamount,
        decimal Discountperc,
        decimal Discountamount,
        short Ishedging,
        int Autohedgingdocno,
        string? Refdocno,
        string? Narration,
        List<MetalSalesFixingDetailLineDto> Lines
    )
    {
        public MetalSalesFixingDetailsDto() : this(
            string.Empty, string.Empty, string.Empty, 0, null, null,
            null, null, null, null, null, null,
            0m, 0m, 0m, null, 0m, null, null,
            0m, 0m, 0m, 0m, 0m, 0m, 0m,
            0m, 0m, 0m, 0m, 0, 0, null, null,
            new List<MetalSalesFixingDetailLineDto>())
        { }
    }
}
