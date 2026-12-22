namespace GenbaseGoldReports.Application.Features.Accounting.Dtos
{
    public class JournalLineDto
    {
        public int Slno { get; set; }
        public string Accode { get; set; } = string.Empty;
        public string AccountName { get; set; } = string.Empty;
        public string Drcr { get; set; } = "Dr";
        public decimal Lcamount { get; set; }
        public decimal Fcamount { get; set; }
        public string Currcode { get; set; } = "AED";
        public decimal Currrate { get; set; } = 1.0m;
        public decimal Taxrate { get; set; }
        public decimal Taxamt { get; set; }
        public decimal Lctotalamt { get; set; }
        public string Mdrcr { get; set; } = "Dr";
        public decimal Puqty { get; set; }
        public string Mtlcode { get; set; } = "G";
        public string Mtltype { get; set; } = "G";
        public string Lnarration { get; set; } = string.Empty;
        public string Partycode { get; set; } = "0";
        public string ContraAccountName { get; set; } = string.Empty;
        public string Jobref { get; set; } = string.Empty;
    }
}
