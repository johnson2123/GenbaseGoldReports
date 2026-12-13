using GenbaseGoldReports.Application.Features.Accounting.Dtos;
using MediatR;

namespace GenbaseGoldReports.Application.Features.Accounting.Commands.CreateCurrencyReceipt
{
    public record CreateCurrencyReceiptCommand(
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
        List<CreateCurrencyReceiptLineDto> Lines
    ) : IRequest<int>;
}
