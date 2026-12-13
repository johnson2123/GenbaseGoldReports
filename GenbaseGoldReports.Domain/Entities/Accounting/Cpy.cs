namespace GenbaseGoldReports.Domain.Entities.Accounting
{
    public class Cpy
    {
        public string Brncode { get; set; } = string.Empty;
        public string Divcode { get; set; } = "DV01";
        public string Doctype { get; set; } = "CPY";
        public int Docno { get; set; }

        public string? Mdoctype { get; set; } = "PAY";
        public string? Sdoctype { get; set; } = "CPY";
        public string? Slno { get; set; }
        public string? Partycode { get; set; }
        public string? Curr { get; set; }
        public string? Currcode { get; set; }
        public decimal? Currrate { get; set; }
        public decimal? Totgrossamt { get; set; }
        public DateTime? Docdate { get; set; }
        public decimal? Totnetamtfc { get; set; }
        public decimal? Totnetamtbc { get; set; }
        public string? Addr1 { get; set; }
        public decimal? Totamtfc { get; set; }
        public decimal? Totaddamtfc { get; set; }
        public decimal? Totdedamtfc { get; set; }
        public string? Hnarration { get; set; }
        public decimal? Allocamtbc { get; set; }
        public decimal? Balamtbc { get; set; }
        public int? Mainslno { get; set; }
        public string? Fccurr { get; set; }
        public string? Reference { get; set; }
        public decimal? Totalamt { get; set; }
        public decimal? Taxamt { get; set; }
        public decimal? Totalplustaxamt { get; set; }
        public string? Partytrn { get; set; }
        public string? Loantype { get; set; }
        public string? Stimestamp { get; set; }
        public DateTime? Timestamp { get; set; }
        public decimal? Gtotnetamtfc { get; set; }
        public string? Partyname { get; set; }
        public decimal? Taxamt2 { get; set; }
        public decimal? Gtotnetamtbc { get; set; }
        public short? Printpdf { get; set; }
        public string? Fixunfix { get; set; }
        public short? Hideheading { get; set; }
        public string? Loccode { get; set; }
        public string? Usercode { get; set; }

        public virtual ICollection<Cpydet> Details { get; set; } = new List<Cpydet>();
    }
}
