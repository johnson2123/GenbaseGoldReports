namespace GenbaseGoldReports.Domain.Entities.Accounting
{
    public class Journal
    {
        public string Brncode { get; set; } = "HO";
        public string Divcode { get; set; } = "DV01";
        public string Mdoctype { get; set; } = "JRV";
        public string Sdoctype { get; set; } = "JRV";
        public string Doctype { get; set; } = "JRV";
        public int Docno { get; set; }
        public string? Slno { get; set; } = "100001";
        public string? Partycode { get; set; } = "0";
        public string? Curr { get; set; } = "AED";
        public string? Curr1 { get; set; } = "AED";
        public string? Currcode { get; set; } = "AED";
        public decimal Currrate { get; set; } = 1.0000m;
        public DateTime Docdate { get; set; } = DateTime.UtcNow.Date;
        public decimal Totnetamtfc { get; set; }
        public decimal Totnetamtbc { get; set; }
        public string? Addr1 { get; set; } = "0";
        public decimal Totamtfc { get; set; }
        public decimal Totaddamtfc { get; set; }
        public decimal Totdedamtfc { get; set; }
        public string? Hnarration { get; set; }
        public decimal Lctotalamt { get; set; }
        public decimal Fctotalamt { get; set; }
        public decimal Totalamtdr { get; set; }
        public decimal Totalamtcr { get; set; }
        public decimal Diffamt { get; set; }
        public string? Jobref { get; set; } = "0";
        public short Profitjv { get; set; }
        public decimal Fixingprofit { get; set; }
        public short Printpdf { get; set; }
        public string? Fixunfix { get; set; } = "0";
        public string? Stimestamp { get; set; }
        public string? Loccode { get; set; } = "L001";
        public string? Usercode { get; set; } = "0";

        public ICollection<Journaldet> Details { get; set; } = new List<Journaldet>();
    }
}
