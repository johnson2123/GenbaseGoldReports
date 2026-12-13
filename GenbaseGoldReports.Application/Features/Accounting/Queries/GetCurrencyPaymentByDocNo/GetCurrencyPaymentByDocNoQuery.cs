using GenbaseGoldReports.Application.Features.Accounting.Dtos;
using MediatR;

namespace GenbaseGoldReports.Application.Features.Accounting.Queries.GetCurrencyPaymentByDocNo
{
    public record GetCurrencyPaymentByDocNoQuery(int Docno, string Brncode = "HO") : IRequest<CurrencyPaymentDetailDto?>;
}
