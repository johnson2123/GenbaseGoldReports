using GenbaseGoldReports.Domain.Entities.Accounting;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GenbaseGoldReports.Infrastructure.Persistence.Configurations.Application
{
    public class JournalConfiguration : IEntityTypeConfiguration<Journal>
    {
        public void Configure(EntityTypeBuilder<Journal> builder)
        {
            builder.ToTable("journal");

            builder.HasKey(e => new { e.Brncode, e.Divcode, e.Doctype, e.Docno });

            builder.Property(e => e.Brncode).HasColumnName("brncode").HasMaxLength(4).IsUnicode(false);
            builder.Property(e => e.Divcode).HasColumnName("divcode").HasMaxLength(4).IsUnicode(false);
            builder.Property(e => e.Mdoctype).HasColumnName("mdoctype").HasMaxLength(3).IsUnicode(false);
            builder.Property(e => e.Sdoctype).HasColumnName("sdoctype").HasMaxLength(4).IsUnicode(false);
            builder.Property(e => e.Doctype).HasColumnName("doctype").HasMaxLength(6).IsUnicode(false);
            builder.Property(e => e.Docno).HasColumnName("DOCNO");
            builder.Property(e => e.Slno).HasColumnName("slno").HasMaxLength(6).IsUnicode(false);
            builder.Property(e => e.Partycode).HasColumnName("partycode").HasMaxLength(6).IsUnicode(false);
            builder.Property(e => e.Curr).HasColumnName("curr").HasMaxLength(3).IsUnicode(false);
            builder.Property(e => e.Curr1).HasColumnName("curr1").HasMaxLength(3).IsUnicode(false);
            builder.Property(e => e.Currcode).HasColumnName("currcode").HasMaxLength(3).IsUnicode(false);
            builder.Property(e => e.Currrate).HasColumnName("currrate").HasPrecision(16, 4);
            builder.Property(e => e.Docdate).HasColumnName("docdate");
            builder.Property(e => e.Totnetamtfc).HasColumnName("totnetamtfc").HasPrecision(16, 4);
            builder.Property(e => e.Totnetamtbc).HasColumnName("totnetamtbc").HasPrecision(16, 4);
            builder.Property(e => e.Addr1).HasColumnName("addr1").HasMaxLength(55).IsUnicode(false);
            builder.Property(e => e.Totamtfc).HasColumnName("totamtfc").HasPrecision(14, 2);
            builder.Property(e => e.Totaddamtfc).HasColumnName("totaddamtfc").HasPrecision(14, 2);
            builder.Property(e => e.Totdedamtfc).HasColumnName("totdedamtfc").HasPrecision(14, 2);
            builder.Property(e => e.Hnarration).HasColumnName("hnarration").HasMaxLength(175).IsUnicode(false);
            builder.Property(e => e.Lctotalamt).HasColumnName("lctotalamt").HasPrecision(14, 2);
            builder.Property(e => e.Fctotalamt).HasColumnName("fctotalamt").HasPrecision(14, 2);
            builder.Property(e => e.Totalamtdr).HasColumnName("totalamtdr").HasPrecision(14, 2);
            builder.Property(e => e.Totalamtcr).HasColumnName("totalamtcr").HasPrecision(14, 2);
            builder.Property(e => e.Diffamt).HasColumnName("diffamt").HasPrecision(14, 2);
            builder.Property(e => e.Jobref).HasColumnName("jobref").HasMaxLength(55).IsUnicode(false);
            builder.Property(e => e.Profitjv).HasColumnName("profitjv");
            builder.Property(e => e.Fixingprofit).HasColumnName("fixingprofit").HasPrecision(14, 2);
            builder.Property(e => e.Printpdf).HasColumnName("printpdf");
            builder.Property(e => e.Fixunfix).HasColumnName("fixunfix").HasMaxLength(55).IsUnicode(false);
            builder.Property(e => e.Stimestamp).HasColumnName("stimestamp").HasMaxLength(55).IsUnicode(false);
            builder.Property(e => e.Loccode).HasColumnName("loccode").HasMaxLength(55).IsUnicode(false);
            builder.Property(e => e.Usercode).HasColumnName("usercode").HasMaxLength(55).IsUnicode(false);

            builder.HasMany(e => e.Details)
                .WithOne(d => d.Journal)
                .HasForeignKey(d => new { d.Brncode, d.Divcode, d.Doctype, d.Docno })
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
