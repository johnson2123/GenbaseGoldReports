using GenbaseGoldReports.Application.Features.Accounting.Dtos;
using MediatR;

namespace GenbaseGoldReports.Application.Features.Accounting.Commands.CreateCurrencyPayment
{
    public record CreateCurrencyPaymentCommand(
    string Brncode,
    string Divcode,
    DateTime Docdate,
    string Partycode,
    string Partyname,
    string Currcode,
    decimal Currrate,
    string Hnarration,
    string Reference,
    string Usercode,
    List<CreateCurrencyPaymentLineDto> Lines
) : IRequest<int>;
}
