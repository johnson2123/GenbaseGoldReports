namespace GenbaseGoldReports.Application.Features.Accounting.Queries.GetVoucherLedger
{
    public class VoucherLedgerLineDto
    {
        public string Brncode { get; init; } = string.Empty;
        public string Accode { get; init; } = string.Empty;
        public string AccountName { get; init; } = string.Empty;
        public string LcCurr { get; init; } = "AED";
        public decimal DebitAmount { get; init; }
        public decimal CreditAmount { get; init; }
        public string FcCurr { get; init; } = "AED";
        public decimal DebitFc { get; init; }
        public decimal CreditFc { get; init; }
        public decimal DebitQty { get; init; }
        public decimal CreditQty { get; init; }
    }
}
