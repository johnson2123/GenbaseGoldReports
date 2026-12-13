using GenbaseGoldReports.Domain.Entities.Accounting;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GenbaseGoldReports.Infrastructure.Persistence.Configurations.Application
{
    public class CpydetConfiguration : IEntityTypeConfiguration<Cpydet>
    {
        public void Configure(EntityTypeBuilder<Cpydet> builder)
        {
            builder.ToTable("cpydet");

            builder.HasKey(e => new { e.Brncode, e.Divcode, e.Doctype, e.Docno, e.Slno });

            builder.Property(e => e.Brncode).HasColumnName("brncode").HasMaxLength(4).IsUnicode(false);
            builder.Property(e => e.Divcode).HasColumnName("divcode").HasMaxLength(4).IsUnicode(false);
            builder.Property(e => e.Doctype).HasColumnName("doctype").HasMaxLength(6).IsUnicode(false);
            builder.Property(e => e.Docno).HasColumnName("DOCNO");
            builder.Property(e => e.Slno).HasColumnName("slno");

            builder.Property(e => e.Gord).HasColumnName("gord").HasMaxLength(1).IsUnicode(false);
            builder.Property(e => e.Accode).HasColumnName("accode").HasMaxLength(6).IsUnicode(false);
            builder.Property(e => e.Totalamt).HasColumnName("totalamt").HasColumnType("decimal(16,4)");
            builder.Property(e => e.Discamt).HasColumnName("discamt").HasColumnType("decimal(16,4)");
            builder.Property(e => e.Totalnetamt).HasColumnName("totalnetamt").HasColumnType("decimal(16,4)");
            builder.Property(e => e.Pcs).HasColumnName("pcs");
            builder.Property(e => e.Grqty).HasColumnName("grqty").HasColumnType("decimal(16,4)");
            builder.Property(e => e.Totalrate).HasColumnName("totalrate").HasColumnType("decimal(16,4)");
            builder.Property(e => e.Mdoctype).HasColumnName("mdoctype").HasMaxLength(3).IsUnicode(false);
            builder.Property(e => e.Sdoctype).HasColumnName("sdoctype").HasMaxLength(4).IsUnicode(false);
            builder.Property(e => e.Docdate).HasColumnName("docdate").HasColumnType("datetime");
            builder.Property(e => e.Nfactor).HasColumnName("nfactor");
            builder.Property(e => e.Partycode).HasColumnName("partycode").HasMaxLength(6).IsUnicode(false);
            builder.Property(e => e.Ddchno).HasColumnName("ddchno").HasMaxLength(55).IsUnicode(false);
            builder.Property(e => e.Ddchbank).HasColumnName("ddchbank").HasMaxLength(55).IsUnicode(false);
            builder.Property(e => e.Lcamount).HasColumnName("lcamount").HasColumnType("decimal(14,2)");
            builder.Property(e => e.Fcamount).HasColumnName("fcamount").HasColumnType("decimal(14,2)");
            builder.Property(e => e.Uniqueid).HasColumnName("uniqueid").HasColumnType("decimal(14,2)");
            builder.Property(e => e.Curraccode).HasColumnName("curraccode").HasMaxLength(6).IsUnicode(false);
            builder.Property(e => e.Currsohcode).HasColumnName("currsohcode").HasMaxLength(6).IsUnicode(false);
            builder.Property(e => e.Currcohcode).HasColumnName("currcohcode").HasMaxLength(6).IsUnicode(false);
            builder.Property(e => e.Currrate).HasColumnName("currrate").HasColumnType("decimal(14,5)");
            builder.Property(e => e.Allocamt).HasColumnName("allocamt").HasColumnType("decimal(14,2)");
            builder.Property(e => e.Jobcode).HasColumnName("jobcode").HasMaxLength(6).IsUnicode(false);
            builder.Property(e => e.Jobamount).HasColumnName("jobamount").HasColumnType("decimal(14,2)");
            builder.Property(e => e.Curr).HasColumnName("curr").HasMaxLength(3).IsUnicode(false);
            builder.Property(e => e.Drcr).HasColumnName("drcr").HasMaxLength(2).IsUnicode(false);
            builder.Property(e => e.Acnat).HasColumnName("acnat").HasMaxLength(1).IsUnicode(false);
            builder.Property(e => e.Brnaccode).HasColumnName("brnaccode").HasMaxLength(6).IsUnicode(false);
            builder.Property(e => e.Lnarration).HasColumnName("lnarration").HasMaxLength(5000).IsUnicode(false);
            builder.Property(e => e.Macnat).HasColumnName("macnat").HasMaxLength(2).IsUnicode(false);
            builder.Property(e => e.Puqty).HasColumnName("puqty").HasColumnType("decimal(15,4)");
            builder.Property(e => e.Paymode).HasColumnName("paymode").HasMaxLength(55).IsUnicode(false);
            builder.Property(e => e.Ddchdate).HasColumnName("ddchdate").HasColumnType("datetime");
            builder.Property(e => e.Currcode).HasColumnName("currcode").HasMaxLength(3).IsUnicode(false);
            builder.Property(e => e.Amountlc).HasColumnName("amountlc").HasColumnType("decimal(14,2)");
            builder.Property(e => e.Fccurr).HasColumnName("fccurr").HasMaxLength(3).IsUnicode(false);
            builder.Property(e => e.Exdiff).HasColumnName("exdiff").HasColumnType("decimal(14,2)");
            builder.Property(e => e.Fixrate).HasColumnName("fixrate").HasColumnType("decimal(14,2)");
            builder.Property(e => e.Taxamt).HasColumnName("taxamt").HasColumnType("decimal(14,2)");
            builder.Property(e => e.Depbank).HasColumnName("depbank").HasMaxLength(6).IsUnicode(false);
            builder.Property(e => e.Isposted).HasColumnName("isposted");
            builder.Property(e => e.Mkgamtrec).HasColumnName("mkgamtrec").HasColumnType("decimal(14,2)");
            builder.Property(e => e.Taxamtrec).HasColumnName("taxamtrec").HasColumnType("decimal(14,2)");
            builder.Property(e => e.Otheramtrec).HasColumnName("otheramtrec").HasColumnType("decimal(14,2)");
            builder.Property(e => e.Partytrn).HasColumnName("partytrn").HasMaxLength(55).IsUnicode(false);
            builder.Property(e => e.Trnno).HasColumnName("trnno").HasMaxLength(55).IsUnicode(false);
            builder.Property(e => e.Currfc).HasColumnName("currfc").HasMaxLength(3).IsUnicode(false);
            builder.Property(e => e.Brnfrom).HasColumnName("brnfrom").HasMaxLength(4).IsUnicode(false);
            builder.Property(e => e.Cctype).HasColumnName("cctype").HasMaxLength(10).IsUnicode(false);
            builder.Property(e => e.Cccode).HasColumnName("cccode").HasMaxLength(10).IsUnicode(false);
            builder.Property(e => e.Taxrate).HasColumnName("taxrate").HasColumnType("decimal(14,2)");
            builder.Property(e => e.Lctotalamt).HasColumnName("lctotalamt").HasColumnType("decimal(14,2)");
            builder.Property(e => e.Fixunfix).HasColumnName("fixunfix").HasMaxLength(55).IsUnicode(false);
            builder.Property(e => e.Stimestamp).HasColumnName("stimestamp").HasMaxLength(55).IsUnicode(false);
            builder.Property(e => e.Loccode).HasColumnName("loccode").HasMaxLength(55).IsUnicode(false);
            builder.Property(e => e.Usercode).HasColumnName("usercode").HasMaxLength(55).IsUnicode(false);
        }
    }
}
