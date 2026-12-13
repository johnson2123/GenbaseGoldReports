namespace GenbaseGoldReports.Domain.Entities.Accounting
{
    public class Cpydet
    {
        public string Brncode { get; set; } = string.Empty;
        public string Divcode { get; set; } = "DV01";
        public string Doctype { get; set; } = "CPY";
        public int Docno { get; set; }
        public int Slno { get; set; }

        public string? Gord { get; set; }
        public string? Accode { get; set; }
        public decimal? Totalamt { get; set; }
        public decimal? Discamt { get; set; }
        public decimal? Totalnetamt { get; set; }
        public int? Pcs { get; set; }
        public decimal? Grqty { get; set; }
        public decimal? Totalrate { get; set; }
        public string? Mdoctype { get; set; } = "PAY";
        public string? Sdoctype { get; set; } = "CPY";
        public DateTime? Docdate { get; set; }
        public int? Nfactor { get; set; }
        public string? Partycode { get; set; }
        public string? Ddchno { get; set; }
        public string? Ddchbank { get; set; }
        public decimal? Lcamount { get; set; }
        public decimal? Fcamount { get; set; }
        public decimal? Uniqueid { get; set; }
        public string? Curraccode { get; set; }
        public string? Currsohcode { get; set; }
        public string? Currcohcode { get; set; }
        public decimal? Currrate { get; set; }
        public decimal? Allocamt { get; set; }
        public string? Jobcode { get; set; }
        public decimal? Jobamount { get; set; }
        public string? Curr { get; set; }
        public string? Drcr { get; set; }
        public string? Acnat { get; set; }
        public string? Brnaccode { get; set; }
        public string? Lnarration { get; set; }
        public string? Macnat { get; set; }
        public decimal? Puqty { get; set; }
        public string? Paymode { get; set; }
        public DateTime? Ddchdate { get; set; }
        public string? Currcode { get; set; }
        public decimal? Amountlc { get; set; }
        public string? Fccurr { get; set; }
        public decimal? Exdiff { get; set; }
        public decimal? Fixrate { get; set; }
        public decimal? Taxamt { get; set; }
        public string? Depbank { get; set; }
        public short? Isposted { get; set; }
        public decimal? Mkgamtrec { get; set; }
        public decimal? Taxamtrec { get; set; }
        public decimal? Otheramtrec { get; set; }
        public string? Partytrn { get; set; }
        public string? Trnno { get; set; }
        public string? Currfc { get; set; }
        public string? Brnfrom { get; set; }
        public string? Cctype { get; set; }
        public string? Cccode { get; set; }
        public decimal? Taxrate { get; set; }
        public decimal? Lctotalamt { get; set; }
        public string? Fixunfix { get; set; }
        public string? Stimestamp { get; set; }
        public string? Loccode { get; set; }
        public string? Usercode { get; set; }

        public virtual Cpy? Header { get; set; }
    }
}
