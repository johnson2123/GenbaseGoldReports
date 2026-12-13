namespace GenbaseGoldReports.Application.Features.Accounting.Dtos
{
    public class CurrencyPaymentLineDto
    {
        public int Slno { get; set; }
        public string Accode { get; set; } = string.Empty;
        public string AccountName { get; set; } = string.Empty;
        public string Paymode { get; set; } = "Cash";
        public string Ddchno { get; set; } = string.Empty;
        public DateTime? Ddchdate { get; set; }
        public string Ddchbank { get; set; } = string.Empty;
        public string Currcode { get; set; } = "AED";
        public decimal Currrate { get; set; } = 1m;
        public decimal Lcamount { get; set; }
        public decimal Fcamount { get; set; }
        public decimal Taxrate { get; set; }
        public decimal Taxamt { get; set; }
        public decimal Lctotalamt { get; set; }
        public string Lnarration { get; set; } = string.Empty;
    }
}
