namespace GenbaseGoldReports.Domain.Entities.Sales
{
    public class Msaf
    {
        public string Brncode { get; set; } = string.Empty;
        public string Divcode { get; set; } = string.Empty;
        public string Doctype { get; set; } = string.Empty;
        public int Docno { get; set; }

        public string? Mdoctype { get; set; } = string.Empty;
        public string? Sdoctype { get; set; } = string.Empty;
        public string? Slno { get; set; } = string.Empty;
        public string? Partycode { get; set; } = string.Empty;
        public string? Partyname { get; set; } = string.Empty;
        public string? Curr { get; set; } = string.Empty;
        public string? Curr1 { get; set; } = string.Empty;
        public string? Currcode { get; set; } = string.Empty;
        public decimal? Currrate { get; set; } = 0m;
        public decimal? Totgrossamt { get; set; } = 0m;
        public DateTime? Docdate { get; set; }

        public decimal? Recamtbc1 { get; set; } = 0m;
        public decimal? Recamtbc2 { get; set; } = 0m;
        public decimal? Recamtbc3 { get; set; } = 0m;
        public decimal? Recamtbc4 { get; set; } = 0m;
        public decimal? Recamtbc5 { get; set; } = 0m;
        public string? Recacc1 { get; set; } = string.Empty;
        public string? Recacc2 { get; set; } = string.Empty;
        public string? Recacc3 { get; set; } = string.Empty;
        public string? Recacc4 { get; set; } = string.Empty;
        public string? Recacc5 { get; set; } = string.Empty;
        public decimal? Recamtfc1 { get; set; } = 0m;
        public decimal? Recamtfc2 { get; set; } = 0m;
        public decimal? Recamtfc3 { get; set; } = 0m;
        public decimal? Recamtfc4 { get; set; } = 0m;
        public decimal? Recamtfc5 { get; set; } = 0m;

        public decimal? Totnetamtfc { get; set; } = 0m;
        public decimal? Totnetamtbc { get; set; } = 0m;
        public decimal? Reccurrrate1 { get; set; } = 0m;
        public decimal? Reccurrrate2 { get; set; } = 0m;
        public decimal? Reccurrrate3 { get; set; } = 0m;
        public decimal? Reccurrrate4 { get; set; } = 0m;
        public decimal? Reccurrrate { get; set; } = 0m;
        public decimal? Totalrec { get; set; } = 0m;
        public decimal? Cashrec { get; set; } = 0m;
        public decimal? Visarec { get; set; } = 0m;
        public decimal? Mastrec { get; set; } = 0m;
        public decimal? Amtdue { get; set; } = 0m;
        public decimal? Balamt { get; set; } = 0m;
        public decimal? Cash { get; set; } = 0m;
        public decimal? Roundamt { get; set; } = 0m;

        public string? Addr1 { get; set; } = string.Empty;
        public string? Narration { get; set; } = string.Empty;
        public string? Mtltype { get; set; } = string.Empty;
        public string? Ratetype { get; set; } = string.Empty;
        public decimal? Gsrate { get; set; } = 0m;
        public decimal? Gramrate { get; set; } = 0m;
        public string? Sman { get; set; } = string.Empty;
        public decimal? Totamtfc { get; set; } = 0m;
        public decimal? Totgrqty { get; set; } = 0m;
        public decimal? Totpuqty { get; set; } = 0m;
        public string? Hnarration { get; set; } = string.Empty;
        public decimal? Amtpaid { get; set; } = 0m;
        public string? Refdocno { get; set; } = string.Empty;
        public string? Refaccode { get; set; } = string.Empty;
        public decimal? Totdedamtfc { get; set; } = 0m;
        public decimal? Totaddamtfc { get; set; } = 0m;
        public string? Stkcode1 { get; set; } = string.Empty;
        public decimal? Grqty1 { get; set; } = 0m;
        public decimal? Puqty1 { get; set; } = 0m;
        public decimal? Purity1 { get; set; } = 0m;
        public string? Mpydocno { get; set; } = string.Empty;
        public decimal? Gozrate { get; set; } = 0m;
        public string? Fixunfix { get; set; } = string.Empty;
        public string? Impexptype { get; set; } = string.Empty;
        public decimal? Ozfactor { get; set; } = 0m;
        public string? Stimestamp { get; set; } = string.Empty;
        public string? Bankorparty { get; set; } = "0";
        public decimal? Discountamount { get; set; } = 0m;
        public decimal? Discountperc { get; set; } = 0m;
        public decimal? Premiumamount { get; set; } = 0m;
        public decimal? Premiumperc { get; set; } = 0m;
        public decimal? Usdrate { get; set; } = 0m;
        public decimal? Partyamount { get; set; } = 0m;
        public string? Currfc { get; set; } = "0";
        public decimal? Gramratefc { get; set; } = 0m;
        public decimal? Partyamountfc { get; set; } = 0m;
        public string? Lccurr { get; set; } = string.Empty;

        public decimal? Rcmtaxableamt { get; set; } = 0m;
        public decimal? Rcmtaxamt { get; set; } = 0m;
        public decimal? Rcmtotalamt { get; set; } = 0m;
        public decimal? Mkgtaxableamt { get; set; } = 0m;
        public decimal? Mkgtaxamt { get; set; } = 0m;
        public decimal? Mkgtotalamt { get; set; } = 0m;
        public decimal? Zrotaxableamt { get; set; } = 0m;
        public decimal? Exmtaxableamt { get; set; } = 0m;
        public decimal? Totaltaxableamt { get; set; } = 0m;
        public decimal? Totaltaxamt { get; set; } = 0m;
        public decimal? Totalamount { get; set; } = 0m;
        public decimal? Totalmtlamt { get; set; } = 0m;
        public decimal? Totalpartyamt { get; set; } = 0m;
        public decimal? Gtotalamt { get; set; } = 0m;
        public decimal? Goldamt { get; set; } = 0m;
        public decimal? Makingvalue { get; set; } = 0m;
        public decimal? Metalplusmaking { get; set; } = 0m;
        public decimal? Totalvat { get; set; } = 0m;
        public decimal? Makingplusmakingvat { get; set; } = 0m;
        public string? Ratetype2 { get; set; } = "GOZ";
        public int? Brndocno { get; set; } = 0;
        public decimal? Invoicetotalbeforercm { get; set; } = 0m;
        public string? Partytrn { get; set; } = string.Empty;
        public string? Docrefno { get; set; } = string.Empty;
        public decimal? Mkggrossamt { get; set; } = 0m;
        public short? Ishedging { get; set; } = 0;
        public int? Autohedgingdocno { get; set; } = 0;
        public short? Printpdf { get; set; } = 0;
        public decimal? Mtltaxamt { get; set; } = 0m;
        public decimal? Totmkgamt { get; set; } = 0m;
        public string? Stksubcode { get; set; } = string.Empty;
        public string? Loccode { get; set; } = string.Empty;
        public string? Usercode { get; set; } = string.Empty;

        public ICollection<Msafdet> Details { get; set; } = new List<Msafdet>();
    }
}
