using GenbaseGoldReports.Application.Features.Accounting.Dtos;
using MediatR;

namespace GenbaseGoldReports.Application.Features.Accounting.Queries.GetCurrencyReceiptByDocNo
{
    public record GetCurrencyReceiptByDocNoQuery(int Docno, string Brncode = "HO") : IRequest<CurrencyReceiptDetailDto?>;
}
