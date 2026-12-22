using GenbaseGoldReports.Domain.Entities.Accounting;
using GenbaseGoldReports.Domain.Entities.Masters;
using GenbaseGoldReports.Domain.Entities.Purchases;
using GenbaseGoldReports.Domain.Entities.Sales;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace GenbaseGoldReports.Application.Common.Interfaces
{
    public interface IApplicationDbContext
    {
        DbSet<Docmst> Docmsts { get; }
        DbSet<Msal> Msals { get; }
        DbSet<Msaldet> Msaldets { get; }
        DbSet<Accmst> Accmsts { get; }
        DbSet<Actypes> Actypes { get; }
        DbSet<Accdet> Accdets { get; }
        DbSet<Classmst> Classmsts { get; }
        DbSet<Currmst> Currmsts { get; }
        DbSet<Configmst> Configmsts { get; }
        DbSet<Metalmaster> Metalmasters { get; }
        DbSet<Karatmst> Karatmsts { get; }
        DbSet<Mtltypemst> Mtltypemsts { get; }
        DbSet<Uommst> Uommsts { get; }
        DbSet<Catmst> Catmsts { get; }
        DbSet<Subcatmst> Subcatmsts { get; }
        DbSet<Typemst> Typemsts { get; }
        DbSet<Brandmst> Brandmsts { get; }
        DbSet<Lccmst> Lccmsts { get; }
        DatabaseFacade Database { get; }
        DbSet<Stocktransdet> Stocktransdets { get; }
        DbSet<Msaf> Msafs { get; }
        DbSet<Msafdet> Msafdets { get; }
        DbSet<Mpur> Mpurs { get; }
        DbSet<Mpurdet> Mpurdets { get; }
        DbSet<Mpuf> Mpufs { get; }
        DbSet<Mpufdet> Mpufdets { get; }
        DbSet<Ledgertran> Ledgertrans { get; }
        DbSet<Crc> Crcs { get; }
        DbSet<Crcdet> Crcdets { get; }
        DbSet<Cpy> Cpys { get; }
        DbSet<Cpydet> Cpydets { get; }
        DbSet<Journal> Journals { get; }
        DbSet<Journaldet> Journaldets { get; }

        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
