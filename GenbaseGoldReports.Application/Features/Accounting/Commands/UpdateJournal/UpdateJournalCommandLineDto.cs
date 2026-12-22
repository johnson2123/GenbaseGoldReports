namespace GenbaseGoldReports.Application.Features.Accounting.Commands.UpdateJournal
{
    public record UpdateJournalCommandLineDto(
        int Slno,
        string Accode,
        string Drcr,            // "Dr" or "Cr"
        decimal Lcamount,
        decimal Fcamount,
        string Currcode,
        decimal Currrate,
        decimal Taxrate,
        decimal Taxamt,
        decimal Lctotalamt,
        string Mdrcr,           // "Dr" or "Cr"
        decimal Puqty,
        string? Mtlcode,        // e.g. "G"
        string? Mtltype,        // e.g. "G"
        string? Lnarration,
        string? Partycode,      // Contra account code
        string? Jobref
    );
}
