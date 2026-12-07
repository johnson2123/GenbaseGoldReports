namespace GenbaseGoldReports.Application.Features.Accounting.Queries.GetVoucherLedger
{
    public class VoucherLedgerDto
    {
        public string Doctype { get; init; } = string.Empty;
        public int Docno { get; init; }
        public DateTime? Docdate { get; init; }
        public List<VoucherLedgerLineDto> Lines { get; init; } = new();
        public decimal TotalDebitAmount { get; init; }
        public decimal TotalCreditAmount { get; init; }
        public decimal TotalDebitFc { get; init; }
        public decimal TotalCreditFc { get; init; }
        public decimal TotalDebitQty { get; init; }
        public decimal TotalCreditQty { get; init; }
    }
}
