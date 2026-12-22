using MediatR;

namespace GenbaseGoldReports.Application.Features.Accounting.Commands.CreateJournal
{
    public record CreateJournalCommand(
        string Brncode,
        string? Divcode,
        DateTime Docdate,
        string? Currcode,
        decimal Currrate,
        string? Hnarration,
        string? Jobref,
        string? Usercode,
        List<CreateJournalCommandLineDto> Lines
    ) : IRequest<int>;
}
