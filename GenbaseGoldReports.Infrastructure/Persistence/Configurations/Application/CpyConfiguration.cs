using GenbaseGoldReports.Domain.Entities.Accounting;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GenbaseGoldReports.Infrastructure.Persistence.Configurations.Application
{
    public class CpyConfiguration : IEntityTypeConfiguration<Cpy>
    {
        public void Configure(EntityTypeBuilder<Cpy> builder)
        {
            builder.ToTable("cpy");

            builder.HasKey(e => new { e.Brncode, e.Divcode, e.Doctype, e.Docno });

            builder.HasMany(e => e.Details)
                .WithOne(d => d.Header)
                .HasForeignKey(d => new { d.Brncode, d.Divcode, d.Doctype, d.Docno })
                .OnDelete(DeleteBehavior.Cascade);

            builder.Property(e => e.Brncode).HasColumnName("brncode").HasMaxLength(4).IsUnicode(false);
            builder.Property(e => e.Divcode).HasColumnName("divcode").HasMaxLength(4).IsUnicode(false);
            builder.Property(e => e.Mdoctype).HasColumnName("mdoctype").HasMaxLength(3).IsUnicode(false);
            builder.Property(e => e.Sdoctype).HasColumnName("sdoctype").HasMaxLength(4).IsUnicode(false);
            builder.Property(e => e.Doctype).HasColumnName("doctype").HasMaxLength(6).IsUnicode(false);
            builder.Property(e => e.Docno).HasColumnName("DOCNO");
            builder.Property(e => e.Slno).HasColumnName("slno").HasMaxLength(6).IsUnicode(false);
            builder.Property(e => e.Partycode).HasColumnName("partycode").HasMaxLength(6).IsUnicode(false);
            builder.Property(e => e.Curr).HasColumnName("curr").HasMaxLength(3).IsUnicode(false);
            builder.Property(e => e.Currcode).HasColumnName("currcode").HasMaxLength(3).IsUnicode(false);
            builder.Property(e => e.Currrate).HasColumnName("currrate").HasColumnType("decimal(16,4)");
            builder.Property(e => e.Totgrossamt).HasColumnName("totgrossamt").HasColumnType("decimal(16,4)");
            builder.Property(e => e.Docdate).HasColumnName("docdate").HasColumnType("datetime");
            builder.Property(e => e.Totnetamtfc).HasColumnName("totnetamtfc").HasColumnType("decimal(16,4)");
            builder.Property(e => e.Totnetamtbc).HasColumnName("totnetamtbc").HasColumnType("decimal(16,4)");
            builder.Property(e => e.Addr1).HasColumnName("addr1").HasMaxLength(55).IsUnicode(false);
            builder.Property(e => e.Totamtfc).HasColumnName("totamtfc").HasColumnType("decimal(14,2)");
            builder.Property(e => e.Totaddamtfc).HasColumnName("totaddamtfc").HasColumnType("decimal(14,2)");
            builder.Property(e => e.Totdedamtfc).HasColumnName("totdedamtfc").HasColumnType("decimal(14,2)");
            builder.Property(e => e.Hnarration).HasColumnName("hnarration").HasMaxLength(5000).IsUnicode(false);
            builder.Property(e => e.Allocamtbc).HasColumnName("allocamtbc").HasColumnType("decimal(14,2)");
            builder.Property(e => e.Balamtbc).HasColumnName("balamtbc").HasColumnType("decimal(14,2)");
            builder.Property(e => e.Mainslno).HasColumnName("mainslno");
            builder.Property(e => e.Fccurr).HasColumnName("fccurr").HasMaxLength(3).IsUnicode(false);
            builder.Property(e => e.Reference).HasColumnName("reference").HasMaxLength(55).IsUnicode(false);
            builder.Property(e => e.Totalamt).HasColumnName("totalamt").HasColumnType("decimal(14,2)");
            builder.Property(e => e.Taxamt).HasColumnName("taxamt").HasColumnType("decimal(14,2)");
            builder.Property(e => e.Totalplustaxamt).HasColumnName("totalplustaxamt").HasColumnType("decimal(14,2)");
            builder.Property(e => e.Partytrn).HasColumnName("partytrn").HasMaxLength(55).IsUnicode(false);
            builder.Property(e => e.Loantype).HasColumnName("loantype").HasMaxLength(6).IsUnicode(false);
            builder.Property(e => e.Stimestamp).HasColumnName("stimestamp").HasMaxLength(55).IsUnicode(false);
            builder.Property(e => e.Timestamp).HasColumnName("timestamp").HasColumnType("datetime");
            builder.Property(e => e.Gtotnetamtfc).HasColumnName("gtotnetamtfc").HasColumnType("decimal(14,2)");
            builder.Property(e => e.Partyname).HasColumnName("partyname").HasMaxLength(55).IsUnicode(false);
            builder.Property(e => e.Taxamt2).HasColumnName("taxamt2").HasColumnType("decimal(14,2)");
            builder.Property(e => e.Gtotnetamtbc).HasColumnName("gtotnetamtbc").HasColumnType("decimal(14,2)");
            builder.Property(e => e.Printpdf).HasColumnName("printpdf");
            builder.Property(e => e.Fixunfix).HasColumnName("fixunfix").HasMaxLength(55).IsUnicode(false);
            builder.Property(e => e.Hideheading).HasColumnName("hideheading");
            builder.Property(e => e.Loccode).HasColumnName("loccode").HasMaxLength(55).IsUnicode(false);
            builder.Property(e => e.Usercode).HasColumnName("usercode").HasMaxLength(55).IsUnicode(false);
        }
    }
}
