namespace GenbaseGoldReports.Application.Features.Accounting.Dtos
{
    public class CurrencyReceiptListDto
    {
        public string Brncode { get; set; } = "HO";
        public string Divcode { get; set; } = "DV01";
        public string Doctype { get; set; } = "CRC";
        public int Docno { get; set; }
        public DateTime Docdate { get; set; }
        public string Partycode { get; set; } = string.Empty;
        public string Partyname { get; set; } = string.Empty;
        public string Currcode { get; set; } = "AED";
        public decimal Currrate { get; set; } = 1m;
        public decimal Totnetamtbc { get; set; }
        public decimal Taxamt2 { get; set; }
        public decimal Gtotnetamtbc { get; set; }
        public string Hnarration { get; set; } = string.Empty;
        public string Reference { get; set; } = string.Empty;
    }
}
