using GenbaseGoldReports.Application.Features.Accounting.Dtos;
using MediatR;

namespace GenbaseGoldReports.Application.Features.Accounting.Queries.GetJournalByDocNo
{
    public record GetJournalByDocNoQuery(
        int Docno,
        string Brncode = "HO"
    ) : IRequest<JournalDetailDto?>;
}
