namespace GenbaseGoldReports.Domain.Entities.Accounting
{
    public class Ledgertran
    {
        public string? Accode { get; set; } = string.Empty;
        public decimal? Lcamount { get; set; } = 0m;
        public decimal? Fcamount { get; set; } = 0m;
        public int? Docno { get; set; } = 0;
        public string? Brncode { get; set; } = string.Empty;
        public string? Doctype { get; set; } = string.Empty;
        public string? Draccode { get; set; } = string.Empty;
        public string? Craccode { get; set; } = string.Empty;
        public decimal? Jclcamount { get; set; } = 0m;
        public decimal? Jcfcamount { get; set; } = 0m;
        public decimal? Rclcamount { get; set; } = 0m;
        public decimal? Rcfcamount { get; set; } = 0m;
        public string? Jccode { get; set; } = string.Empty;
        public string? Rccode { get; set; } = string.Empty;
        public DateTime? Docdate { get; set; }
        public decimal? Mtlqty { get; set; } = 0m;
        public string? Lccurr { get; set; } = string.Empty;
        public string? Fccurr { get; set; } = string.Empty;
        public string? Itemcode { get; set; } = string.Empty;
        public string? Hnarration { get; set; } = string.Empty;
        public string? Mtltype { get; set; } = string.Empty;
        public string? Refaccode { get; set; } = string.Empty;
        public decimal? Currrate { get; set; } = 1m;
        public string? Currcode { get; set; } = string.Empty;
        public decimal? Lcallocated { get; set; } = 0m;
        public decimal? Lcbalance { get; set; } = 0m;
        public decimal? Fcallocated { get; set; } = 0m;
        public decimal? Fcbalance { get; set; } = 0m;
        public string? Jobref { get; set; } = string.Empty;
        public decimal? Mtlbalance { get; set; } = 0m;
        public decimal? Mtlallocated { get; set; } = 0m;
        public int? Mainslno { get; set; } = 0;
        public string? Custloccode { get; set; } = string.Empty;
        public int? Slno { get; set; } = 0;
        public string? Stimestamp { get; set; } = string.Empty;
        public DateTime? Timestamp { get; set; }
        public int? Slno3 { get; set; } = 0;
        public string? Loccode { get; set; } = string.Empty;
        public string? Usercode { get; set; } = string.Empty;
    }
}
