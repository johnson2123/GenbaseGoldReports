namespace GenbaseGoldReports.Application.Features.Accounting.Dtos
{
    public record CreateCurrencyReceiptLineDto(
        string Accode,
        string Paymode,
        string Ddchno,
        DateTime? Ddchdate,
        string Ddchbank,
        string Currcode,
        decimal Currrate,
        decimal Lcamount,
        decimal Fcamount,
        decimal Taxrate,
        decimal Taxamt,
        string Lnarration
    );
}
