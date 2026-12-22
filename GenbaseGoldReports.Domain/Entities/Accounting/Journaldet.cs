namespace GenbaseGoldReports.Domain.Entities.Accounting
{
    public class Journaldet
    {
        public string Brncode { get; set; } = "HO";
        public string Divcode { get; set; } = "DV01";
        public string Mdoctype { get; set; } = "JRV";
        public string Sdoctype { get; set; } = "JRV";
        public string Doctype { get; set; } = "JRV";
        public int Docno { get; set; }
        public int Slno { get; set; }
        public string? Gord { get; set; } = "0";
        public string? Stkcode { get; set; } = "0";
        public string Accode { get; set; } = null!;
        public decimal Totalamt { get; set; }
        public decimal Discamt { get; set; }
        public decimal Totalnetamt { get; set; }
        public int Pcs { get; set; }
        public decimal Grqty { get; set; }
        public decimal Totalrate { get; set; }
        public DateTime Docdate { get; set; } = DateTime.UtcNow.Date;
        public int Nfactor { get; set; }
        public string? Partycode { get; set; } = "0";
        public string? Ddchno { get; set; } = "0";
        public string? Ddchbank { get; set; } = "0";
        public decimal Lcamount { get; set; }
        public decimal Fcamount { get; set; }
        public decimal Uniqueid { get; set; } = 1m;
        public string? Acnat { get; set; } = "1";
        public string? Refcode { get; set; } = "0";
        public decimal Allocamt { get; set; }
        public decimal Lcamountdr { get; set; }
        public decimal Fcamountdr { get; set; }
        public decimal Lcamountcr { get; set; }
        public decimal Fcamountcr { get; set; }
        public string Drcr { get; set; } = "Dr";
        public string Mdrcr { get; set; } = "Dr";
        public decimal Purity { get; set; }
        public decimal Puqty { get; set; }
        public string? Mtlcode { get; set; } = "G";
        public string? Lnarration { get; set; }
        public string? Curr { get; set; } = "AED";
        public string? Macnat { get; set; } = "1";
        public string? Mtltype { get; set; } = "G";
        public string? Jobref { get; set; } = "0";
        public decimal Currrate { get; set; } = 1.00000m;
        public string? Fccurr { get; set; } = "AED";
        public decimal Exdiff { get; set; }
        public string? Currcode { get; set; } = "AED";
        public decimal Taxrate { get; set; }
        public decimal Taxamt { get; set; }
        public string? Trnno { get; set; } = "0";
        public string? Partytrn { get; set; } = "0";
        public decimal Xcurrlossgain { get; set; }
        public decimal Xcurrlossgainlc { get; set; }
        public string? Xcurr { get; set; } = "0";
        public string? Currfc { get; set; } = "AED";
        public string? Brnfrom { get; set; } = "HO";
        public string? Cctype { get; set; } = "0";
        public string? Cccode { get; set; } = "0";
        public decimal Lctotalamt { get; set; }
        public int Slno2 { get; set; }
        public string? Stimestamp { get; set; }
        public string? Fixunfix { get; set; } = "0";
        public string? Loccode { get; set; } = "L001";
        public string? Usercode { get; set; } = "0";

        public Journal? Journal { get; set; }
    }
}
