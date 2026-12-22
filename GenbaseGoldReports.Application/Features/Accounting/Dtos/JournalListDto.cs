namespace GenbaseGoldReports.Application.Features.Accounting.Dtos
{
    public class JournalListDto
    {
        public string Brncode { get; set; } = "HO";
        public string Divcode { get; set; } = "DV01";
        public string Doctype { get; set; } = "JRV";
        public int Docno { get; set; }
        public DateTime Docdate { get; set; }
        public string Currcode { get; set; } = "AED";
        public decimal Currrate { get; set; } = 1.0m;
        public decimal Totalamtdr { get; set; }
        public decimal Totalamtcr { get; set; }
        public decimal Diffamt { get; set; }
        public decimal Lctotalamt { get; set; }
        public decimal Totpuqty { get; set; }
        public string Hnarration { get; set; } = string.Empty;
        public string Jobref { get; set; } = string.Empty;
        public int LineCount { get; set; }
    }
}
