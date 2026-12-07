using MediatR;

namespace GenbaseGoldReports.Application.Features.Accounting.Queries.GetVoucherLedger
{
    public record GetVoucherLedgerQuery(
    string Doctype,
    int Docno,
    string Brncode = "HO") : IRequest<VoucherLedgerDto>;
}
