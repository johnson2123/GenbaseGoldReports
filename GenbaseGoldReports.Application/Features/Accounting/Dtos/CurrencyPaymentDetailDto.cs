namespace GenbaseGoldReports.Application.Features.Accounting.Dtos
{
    public class CurrencyPaymentDetailDto : CurrencyPaymentListDto
    {
        public List<CurrencyPaymentLineDto> Lines { get; set; } = new();
    }
}
