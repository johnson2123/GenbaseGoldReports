namespace GenbaseGoldReports.Domain.Entities.Purchases
{
    public class Mpufdet
    {
        public string Brncode { get; set; } = string.Empty;
        public string Divcode { get; set; } = string.Empty;
        public string Doctype { get; set; } = string.Empty;
        public int Docno { get; set; }
        public int Slno { get; set; }

        public string Gord { get; set; } = string.Empty;
        public string Stkcode { get; set; } = string.Empty;
        public string Accode { get; set; } = string.Empty;
        public decimal Totalamt { get; set; } = 0m;
        public decimal Discamt { get; set; } = 0m;
        public decimal Totalnetamt { get; set; } = 0m;
        public int Pcs { get; set; } = 0;
        public decimal Grqty { get; set; } = 0m;
        public decimal Totalrate { get; set; } = 0m;
        public string Mdoctype { get; set; } = string.Empty;
        public string Sdoctype { get; set; } = string.Empty;
        public DateTime Docdate { get; set; }
        public int Nfactor { get; set; } = 1;
        public int Nfactor2 { get; set; } = 0;
        public string Partycode { get; set; } = string.Empty;
        public int Slno2 { get; set; } = 0;
        public string Stksubcode { get; set; } = string.Empty;
        public int Pieces { get; set; } = 0;
        public decimal Cost { get; set; } = 0m;
        public decimal Discperc { get; set; } = 0m;
        public decimal Netcost { get; set; } = 0m;
        public decimal Nettotcost { get; set; } = 0m;
        public string Jobcode { get; set; } = string.Empty;
        public int Jobslno { get; set; } = 0;
        public decimal Jobperc { get; set; } = 0m;
        public decimal Jobamount { get; set; } = 0m;
        public string Uom { get; set; } = string.Empty;
        public decimal Unitweight { get; set; } = 0m;
        public decimal Unitrate { get; set; } = 0m;
        public decimal Amount { get; set; } = 0m;
        public decimal Rsprice { get; set; } = 0m;
        public decimal Price { get; set; } = 0m;
        public string Linenarration { get; set; } = string.Empty;
        public decimal Uniqueid { get; set; } = 0m;
        public decimal Grweight { get; set; } = 0m;
        public decimal Trackno { get; set; } = 0m;
        public decimal Trackslno { get; set; } = 0m;
        public decimal Netamount { get; set; } = 0m;
        public decimal Apurity { get; set; } = 0m;
        public decimal Spurity { get; set; } = 0m;
        public decimal Puqty { get; set; } = 0m;
        public decimal Mtlqty { get; set; } = 0m;
        public decimal Puloss { get; set; } = 0m;
        public decimal Mkgrate { get; set; } = 0m;
        public decimal Mkgamt { get; set; } = 0m;
        public decimal Mtlrate { get; set; } = 0m;
        public decimal Mtlamt { get; set; } = 0m;
        public decimal Lcamount { get; set; } = 0m;
        public decimal Fcamount { get; set; } = 0m;
        public decimal Plqty { get; set; } = 0m;
        public decimal Plamt { get; set; } = 0m;
        public DateTime? Trackdate { get; set; }
        public string Gbatchno { get; set; } = string.Empty;
        public string Drcr { get; set; } = string.Empty;
        public string Mdrcr { get; set; } = string.Empty;
        public string Mtltype { get; set; } = string.Empty;
        public string Currcode { get; set; } = string.Empty;
        public decimal Currrate { get; set; } = 0m;
        public decimal Amountlc { get; set; } = 0m;
        public string Mbarcode { get; set; } = string.Empty;
        public int Orderno { get; set; } = 0;
        public decimal Mkgamtlc { get; set; } = 0m;
        public decimal Mtlamtlc { get; set; } = 0m;
        public decimal Totalamtlc { get; set; } = 0m;
        public string Karat { get; set; } = string.Empty;
        public decimal Stnqty { get; set; } = 0m;
        public decimal Taxamt { get; set; } = 0m;
        public decimal Gtotalamt { get; set; } = 0m;
        public string Purdoctype { get; set; } = string.Empty;
        public string Purdocno { get; set; } = string.Empty;
        public int Purslno { get; set; } = 0;
        public decimal Taxrate { get; set; } = 0m;
        public decimal Taxableamt { get; set; } = 0m;
        public string Lotno { get; set; } = string.Empty;
        public string Suppcode { get; set; } = string.Empty;
        public decimal Mkgcost { get; set; } = 0m;
        public string Fixunfix { get; set; } = string.Empty;
        public string Impexptype { get; set; } = string.Empty;
        public string Partytrn { get; set; } = string.Empty;
        public string Itemcode { get; set; } = string.Empty;
        public decimal Totnetamtfc { get; set; } = 0m;
        public decimal Mkgamtfc { get; set; } = 0m;
        public decimal Mtlamtfc { get; set; } = 0m;
        public decimal Taxamtfc { get; set; } = 0m;
        public decimal Totalamtfc { get; set; } = 0m;
        public decimal Amountfc { get; set; } = 0m;
        public decimal Stnamtfc { get; set; } = 0m;
        public string Currlc { get; set; } = string.Empty;
        public decimal Stnamt { get; set; } = 0m;
        public decimal Mtlratefc { get; set; } = 0m;
        public decimal Gozrate { get; set; } = 0m;
        public string Stimestamp { get; set; } = string.Empty;
        public decimal Rcmtaxableamt { get; set; } = 0m;
        public decimal Mkgtaxableamt { get; set; } = 0m;
        public decimal Zrotaxableamt { get; set; } = 0m;
        public decimal Exmtaxableamt { get; set; } = 0m;
        public decimal Rcmtaxamt { get; set; } = 0m;
        public decimal Mkgtaxamt { get; set; } = 0m;
        public decimal Rcmtotalamt { get; set; } = 0m;
        public decimal Mkgtotalamt { get; set; } = 0m;
        public decimal Totgrqty { get; set; } = 0m;
        public decimal Usdrate { get; set; } = 0m;
        public decimal Ozfactor { get; set; } = 0m;
        public string Curr { get; set; } = string.Empty;
        public decimal Dpremrate { get; set; } = 0m;
        public decimal Dpremamt { get; set; } = 0m;
        public decimal Ddiscrate { get; set; } = 0m;
        public decimal Ddiscamt { get; set; } = 0m;
        public decimal Mtltaxamt { get; set; } = 0m;
        public decimal Mkgtaxamt2 { get; set; } = 0m;
        public decimal Mkgtaxrate { get; set; } = 0m;
        public decimal Ozrate { get; set; } = 0m;
        public string Loccode { get; set; } = string.Empty;
        public string Usercode { get; set; } = string.Empty;

        public Mpuf Header { get; set; } = null!;
    }
}
