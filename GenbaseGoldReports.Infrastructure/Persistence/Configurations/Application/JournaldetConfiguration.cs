using GenbaseGoldReports.Domain.Entities.Accounting;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GenbaseGoldReports.Infrastructure.Persistence.Configurations.Application
{
    public class JournaldetConfiguration : IEntityTypeConfiguration<Journaldet>
    {
        public void Configure(EntityTypeBuilder<Journaldet> builder)
        {
            builder.ToTable("journaldet");

            builder.HasKey(e => new { e.Brncode, e.Divcode, e.Doctype, e.Docno, e.Slno });

            builder.Property(e => e.Brncode).HasColumnName("brncode").HasMaxLength(4).IsUnicode(false);
            builder.Property(e => e.Divcode).HasColumnName("divcode").HasMaxLength(4).IsUnicode(false);
            builder.Property(e => e.Mdoctype).HasColumnName("mdoctype").HasMaxLength(3).IsUnicode(false);
            builder.Property(e => e.Sdoctype).HasColumnName("sdoctype").HasMaxLength(4).IsUnicode(false);
            builder.Property(e => e.Doctype).HasColumnName("doctype").HasMaxLength(6).IsUnicode(false);
            builder.Property(e => e.Docno).HasColumnName("DOCNO");
            builder.Property(e => e.Slno).HasColumnName("slno");
            builder.Property(e => e.Gord).HasColumnName("gord").HasMaxLength(1).IsUnicode(false);
            builder.Property(e => e.Stkcode).HasColumnName("stkcode").HasMaxLength(55).IsUnicode(false);
            builder.Property(e => e.Accode).HasColumnName("accode").HasMaxLength(6).IsUnicode(false);
            builder.Property(e => e.Totalamt).HasColumnName("totalamt").HasPrecision(16, 4);
            builder.Property(e => e.Discamt).HasColumnName("discamt").HasPrecision(16, 4);
            builder.Property(e => e.Totalnetamt).HasColumnName("totalnetamt").HasPrecision(16, 4);
            builder.Property(e => e.Pcs).HasColumnName("pcs");
            builder.Property(e => e.Grqty).HasColumnName("grqty").HasPrecision(16, 4);
            builder.Property(e => e.Totalrate).HasColumnName("totalrate").HasPrecision(16, 4);
            builder.Property(e => e.Docdate).HasColumnName("docdate");
            builder.Property(e => e.Nfactor).HasColumnName("nfactor");
            builder.Property(e => e.Partycode).HasColumnName("partycode").HasMaxLength(6).IsUnicode(false);
            builder.Property(e => e.Ddchno).HasColumnName("ddchno").HasMaxLength(55).IsUnicode(false);
            builder.Property(e => e.Ddchbank).HasColumnName("ddchbank").HasMaxLength(55).IsUnicode(false);
            builder.Property(e => e.Lcamount).HasColumnName("lcamount").HasPrecision(14, 2);
            builder.Property(e => e.Fcamount).HasColumnName("fcamount").HasPrecision(14, 2);
            builder.Property(e => e.Uniqueid).HasColumnName("uniqueid").HasPrecision(14, 2);
            builder.Property(e => e.Acnat).HasColumnName("acnat").HasMaxLength(1).IsUnicode(false);
            builder.Property(e => e.Refcode).HasColumnName("refcode").HasMaxLength(6).IsUnicode(false);
            builder.Property(e => e.Allocamt).HasColumnName("allocamt").HasPrecision(14, 2);
            builder.Property(e => e.Lcamountdr).HasColumnName("lcamountdr").HasPrecision(14, 2);
            builder.Property(e => e.Fcamountdr).HasColumnName("fcamountdr").HasPrecision(14, 2);
            builder.Property(e => e.Lcamountcr).HasColumnName("lcamountcr").HasPrecision(14, 2);
            builder.Property(e => e.Fcamountcr).HasColumnName("fcamountcr").HasPrecision(14, 2);
            builder.Property(e => e.Drcr).HasColumnName("drcr").HasMaxLength(4).IsUnicode(false);
            builder.Property(e => e.Mdrcr).HasColumnName("mdrcr").HasMaxLength(2).IsUnicode(false);
            builder.Property(e => e.Purity).HasColumnName("purity").HasPrecision(14, 2);
            builder.Property(e => e.Puqty).HasColumnName("puqty").HasPrecision(15, 4);
            builder.Property(e => e.Mtlcode).HasColumnName("mtlcode").HasMaxLength(4).IsUnicode(false);
            builder.Property(e => e.Lnarration).HasColumnName("lnarration").HasMaxLength(160).IsUnicode(false);
            builder.Property(e => e.Curr).HasColumnName("curr").HasMaxLength(3).IsUnicode(false);
            builder.Property(e => e.Macnat).HasColumnName("macnat").HasMaxLength(2).IsUnicode(false);
            builder.Property(e => e.Mtltype).HasColumnName("mtltype").HasMaxLength(1).IsUnicode(false);
            builder.Property(e => e.Jobref).HasColumnName("jobref").HasMaxLength(55).IsUnicode(false);
            builder.Property(e => e.Currrate).HasColumnName("currrate").HasPrecision(14, 5);
            builder.Property(e => e.Fccurr).HasColumnName("fccurr").HasMaxLength(3).IsUnicode(false);
            builder.Property(e => e.Exdiff).HasColumnName("exdiff").HasPrecision(14, 2);
            builder.Property(e => e.Currcode).HasColumnName("currcode").HasMaxLength(3).IsUnicode(false);
            builder.Property(e => e.Taxrate).HasColumnName("taxrate").HasPrecision(14, 2);
            builder.Property(e => e.Taxamt).HasColumnName("taxamt").HasPrecision(14, 2);
            builder.Property(e => e.Trnno).HasColumnName("trnno").HasMaxLength(55).IsUnicode(false);
            builder.Property(e => e.Partytrn).HasColumnName("partytrn").HasMaxLength(55).IsUnicode(false);
            builder.Property(e => e.Xcurrlossgain).HasColumnName("xcurrlossgain").HasPrecision(14, 2);
            builder.Property(e => e.Xcurrlossgainlc).HasColumnName("xcurrlossgainlc").HasPrecision(14, 2);
            builder.Property(e => e.Xcurr).HasColumnName("xcurr").HasMaxLength(3).IsUnicode(false);
            builder.Property(e => e.Currfc).HasColumnName("currfc").HasMaxLength(3).IsUnicode(false);
            builder.Property(e => e.Brnfrom).HasColumnName("brnfrom").HasMaxLength(4).IsUnicode(false);
            builder.Property(e => e.Cctype).HasColumnName("cctype").HasMaxLength(10).IsUnicode(false);
            builder.Property(e => e.Cccode).HasColumnName("cccode").HasMaxLength(10).IsUnicode(false);
            builder.Property(e => e.Lctotalamt).HasColumnName("lctotalamt").HasPrecision(14, 2);
            builder.Property(e => e.Slno2).HasColumnName("slno2");
            builder.Property(e => e.Stimestamp).HasColumnName("stimestamp").HasMaxLength(55).IsUnicode(false);
            builder.Property(e => e.Fixunfix).HasColumnName("fixunfix").HasMaxLength(55).IsUnicode(false);
            builder.Property(e => e.Loccode).HasColumnName("loccode").HasMaxLength(55).IsUnicode(false);
            builder.Property(e => e.Usercode).HasColumnName("usercode").HasMaxLength(55).IsUnicode(false);
        }
    }
}
