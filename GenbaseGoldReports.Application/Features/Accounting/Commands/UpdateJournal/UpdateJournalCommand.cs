using MediatR;

namespace GenbaseGoldReports.Application.Features.Accounting.Commands.UpdateJournal
{
    public record UpdateJournalCommand(
        int Docno,
        string Brncode,
        string? Divcode,
        DateTime Docdate,
        string? Currcode,
        decimal Currrate,
        string? Hnarration,
        string? Jobref,
        string? Usercode,
        List<UpdateJournalCommandLineDto> Lines
    ) : IRequest<int>;
}
