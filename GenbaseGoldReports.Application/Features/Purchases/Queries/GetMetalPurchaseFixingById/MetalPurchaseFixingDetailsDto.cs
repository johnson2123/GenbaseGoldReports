namespace GenbaseGoldReports.Application.Features.Purchases.Queries.GetMetalPurchaseFixingById
{
    public record MetalPurchaseFixingDetailsDto
    {
        public string Brncode { get; init; } = string.Empty;
        public string Divcode { get; init; } = string.Empty;
        public string Doctype { get; init; } = string.Empty;
        public int Docno { get; init; }
        public DateTime Docdate { get; init; }
        public string Stimestamp { get; init; } = string.Empty;
        public string Partycode { get; init; } = string.Empty;
        public string Partyname { get; init; } = string.Empty;
        public string Partytrn { get; init; } = string.Empty;
        public string Addr1 { get; init; } = string.Empty;
        public string Sman { get; init; } = string.Empty;
        public string Ratetype { get; init; } = string.Empty;
        public decimal Gozrate { get; init; }
        public decimal Usdrate { get; init; }
        public decimal Gramrate { get; init; }
        public string Curr { get; init; } = string.Empty;
        public decimal Currrate { get; init; }
        public string Fixunfix { get; init; } = string.Empty;
        public string Impexptype { get; init; } = string.Empty;
        public decimal Totgrqty { get; init; }
        public decimal Totpuqty { get; init; }
        public decimal Totalmtlamt { get; init; }
        public decimal Totaltaxamt { get; init; }
        public decimal Mtltaxamt { get; init; }
        public decimal Totgrossamt { get; init; }
        public decimal Partyamount { get; init; }
        public decimal Premiumperc { get; init; }
        public decimal Premiumamount { get; init; }
        public decimal Discountperc { get; init; }
        public decimal Discountamount { get; init; }
        public short Ishedging { get; init; }
        public int Autohedgingdocno { get; init; }
        public string Refdocno { get; init; } = string.Empty;
        public string Narration { get; init; } = string.Empty;
        public List<MetalPurchaseFixingDetailLineDto> Lines { get; init; } = new();
    }
}
