namespace GenbaseGoldReports.Application.Features.Accounting.Dtos
{
    public class CurrencyReceiptDetailDto : CurrencyReceiptListDto
    {
        public List<CurrencyReceiptLineDto> Lines { get; set; } = new();
    }
}
