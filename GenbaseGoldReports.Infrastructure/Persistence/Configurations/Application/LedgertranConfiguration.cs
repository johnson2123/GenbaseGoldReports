using GenbaseGoldReports.Domain.Entities.Accounting;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GenbaseGoldReports.Infrastructure.Persistence.Configurations.Application
{
    public class LedgertranConfiguration : IEntityTypeConfiguration<Ledgertran>
    {
        public void Configure(EntityTypeBuilder<Ledgertran> builder)
        {
            builder.ToTable("ledgertran");
            builder.HasNoKey();

            builder.Property(e => e.Accode).HasColumnName("accode").HasMaxLength(6).IsUnicode(false);
            builder.Property(e => e.Lcamount).HasColumnName("lcamount").HasPrecision(14, 2);
            builder.Property(e => e.Fcamount).HasColumnName("fcamount").HasPrecision(14, 2);
            builder.Property(e => e.Docno).HasColumnName("DOCNO");
            builder.Property(e => e.Brncode).HasColumnName("brncode").HasMaxLength(4).IsUnicode(false);
            builder.Property(e => e.Doctype).HasColumnName("doctype").HasMaxLength(6).IsUnicode(false);
            builder.Property(e => e.Draccode).HasColumnName("draccode").HasMaxLength(6).IsUnicode(false);
            builder.Property(e => e.Craccode).HasColumnName("craccode").HasMaxLength(6).IsUnicode(false);
            builder.Property(e => e.Jclcamount).HasColumnName("jclcamount").HasPrecision(14, 2);
            builder.Property(e => e.Jcfcamount).HasColumnName("jcfcamount").HasPrecision(14, 2);
            builder.Property(e => e.Rclcamount).HasColumnName("rclcamount").HasPrecision(14, 2);
            builder.Property(e => e.Rcfcamount).HasColumnName("rcfcamount").HasPrecision(14, 2);
            builder.Property(e => e.Jccode).HasColumnName("jccode").HasMaxLength(6).IsUnicode(false);
            builder.Property(e => e.Rccode).HasColumnName("rccode").HasMaxLength(6).IsUnicode(false);
            builder.Property(e => e.Docdate).HasColumnName("docdate").HasColumnType("datetime");
            builder.Property(e => e.Mtlqty).HasColumnName("mtlqty").HasPrecision(15, 4);
            builder.Property(e => e.Lccurr).HasColumnName("lccurr").HasMaxLength(3).IsUnicode(false);
            builder.Property(e => e.Fccurr).HasColumnName("fccurr").HasMaxLength(3).IsUnicode(false);
            builder.Property(e => e.Itemcode).HasColumnName("itemcode").HasMaxLength(4).IsUnicode(false);
            builder.Property(e => e.Hnarration).HasColumnName("hnarration").HasMaxLength(255).IsUnicode(false);
            builder.Property(e => e.Mtltype).HasColumnName("mtltype").HasMaxLength(1).IsUnicode(false);
            builder.Property(e => e.Refaccode).HasColumnName("refaccode").HasMaxLength(6).IsUnicode(false);
            builder.Property(e => e.Currrate).HasColumnName("currrate").HasPrecision(14, 5);
            builder.Property(e => e.Currcode).HasColumnName("currcode").HasMaxLength(3).IsUnicode(false);
            builder.Property(e => e.Lcallocated).HasColumnName("lcallocated").HasPrecision(14, 2);
            builder.Property(e => e.Lcbalance).HasColumnName("lcbalance").HasPrecision(14, 2);
            builder.Property(e => e.Fcallocated).HasColumnName("fcallocated").HasPrecision(14, 2);
            builder.Property(e => e.Fcbalance).HasColumnName("fcbalance").HasPrecision(14, 2);
            builder.Property(e => e.Jobref).HasColumnName("jobref").HasMaxLength(55).IsUnicode(false);
            builder.Property(e => e.Mtlbalance).HasColumnName("mtlbalance").HasPrecision(14, 2);
            builder.Property(e => e.Mtlallocated).HasColumnName("mtlallocated").HasPrecision(14, 2);
            builder.Property(e => e.Mainslno).HasColumnName("mainslno");
            builder.Property(e => e.Custloccode).HasColumnName("custloccode").HasMaxLength(55).IsUnicode(false);
            builder.Property(e => e.Slno).HasColumnName("slno");
            builder.Property(e => e.Stimestamp).HasColumnName("stimestamp").HasMaxLength(55).IsUnicode(false);
            builder.Property(e => e.Timestamp).HasColumnName("timestamp").HasColumnType("datetime");
            builder.Property(e => e.Slno3).HasColumnName("slno3");
            builder.Property(e => e.Loccode).HasColumnName("loccode").HasMaxLength(55).IsUnicode(false);
            builder.Property(e => e.Usercode).HasColumnName("usercode").HasMaxLength(55).IsUnicode(false);
        }
    }
}
