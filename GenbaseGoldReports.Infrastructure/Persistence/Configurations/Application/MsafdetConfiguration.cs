using GenbaseGoldReports.Domain.Entities.Sales;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GenbaseGoldReports.Infrastructure.Persistence.Configurations.Application
{
    public class MsafdetConfiguration : IEntityTypeConfiguration<Msafdet>
    {
        public void Configure(EntityTypeBuilder<Msafdet> builder)
        {
            builder.ToTable("msafdet");

            builder.HasKey(e => new { e.Brncode, e.Divcode, e.Doctype, e.Docno, e.Slno });

            builder.Property(e => e.Brncode).HasColumnName("brncode").HasMaxLength(4).IsUnicode(false);
            builder.Property(e => e.Divcode).HasColumnName("divcode").HasMaxLength(4).IsUnicode(false);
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
            builder.Property(e => e.Grqty).HasColumnName("grqty").HasPrecision(15, 4);
            builder.Property(e => e.Totalrate).HasColumnName("totalrate").HasPrecision(16, 4);
            builder.Property(e => e.Mdoctype).HasColumnName("mdoctype").HasMaxLength(3).IsUnicode(false);
            builder.Property(e => e.Sdoctype).HasColumnName("sdoctype").HasMaxLength(4).IsUnicode(false);
            builder.Property(e => e.Docdate).HasColumnName("docdate");
            builder.Property(e => e.Nfactor).HasColumnName("nfactor");
            builder.Property(e => e.Nfactor2).HasColumnName("nfactor2");
            builder.Property(e => e.Partycode).HasColumnName("partycode").HasMaxLength(6).IsUnicode(false);
            builder.Property(e => e.Slno2).HasColumnName("slno2");
            builder.Property(e => e.Stksubcode).HasColumnName("stksubcode").HasMaxLength(55).IsUnicode(false);
            builder.Property(e => e.Pieces).HasColumnName("pieces");
            builder.Property(e => e.Cost).HasColumnName("cost").HasPrecision(16, 4);
            builder.Property(e => e.Discperc).HasColumnName("discperc").HasPrecision(16, 4);
            builder.Property(e => e.Netcost).HasColumnName("netcost").HasPrecision(16, 4);
            builder.Property(e => e.Nettotcost).HasColumnName("nettotcost").HasPrecision(16, 4);
            builder.Property(e => e.Jobcode).HasColumnName("jobcode").HasMaxLength(6).IsUnicode(false);
            builder.Property(e => e.Jobslno).HasColumnName("jobslno");
            builder.Property(e => e.Jobperc).HasColumnName("jobperc").HasPrecision(14, 2);
            builder.Property(e => e.Jobamount).HasColumnName("jobamount").HasPrecision(14, 2);
            builder.Property(e => e.Uom).HasColumnName("uom").HasMaxLength(3).IsUnicode(false);
            builder.Property(e => e.Unitweight).HasColumnName("unitweight").HasPrecision(14, 2);
            builder.Property(e => e.Unitrate).HasColumnName("unitrate").HasPrecision(14, 2);
            builder.Property(e => e.Amount).HasColumnName("amount").HasPrecision(14, 2);
            builder.Property(e => e.Rsprice).HasColumnName("rsprice").HasPrecision(14, 2);
            builder.Property(e => e.Price).HasColumnName("price").HasPrecision(14, 2);
            builder.Property(e => e.Linenarration).HasColumnName("linenarration").HasMaxLength(55).IsUnicode(false);
            builder.Property(e => e.Uniqueid).HasColumnName("uniqueid").HasPrecision(14, 2);
            builder.Property(e => e.Grweight).HasColumnName("grweight").HasPrecision(14, 2);
            builder.Property(e => e.Trackno).HasColumnName("trackno").HasPrecision(14, 2);
            builder.Property(e => e.Trackslno).HasColumnName("trackslno").HasPrecision(14, 2);
            builder.Property(e => e.Netamount).HasColumnName("netamount").HasPrecision(14, 2);
            builder.Property(e => e.Apurity).HasColumnName("apurity").HasPrecision(14, 2);
            builder.Property(e => e.Spurity).HasColumnName("spurity").HasPrecision(14, 5);
            builder.Property(e => e.Puqty).HasColumnName("puqty").HasPrecision(15, 4);
            builder.Property(e => e.Mtlqty).HasColumnName("mtlqty").HasPrecision(15, 4);
            builder.Property(e => e.Puloss).HasColumnName("puloss").HasPrecision(14, 2);
            builder.Property(e => e.Mkgrate).HasColumnName("mkgrate").HasPrecision(14, 2);
            builder.Property(e => e.Mkgamt).HasColumnName("mkgamt").HasPrecision(14, 2);
            builder.Property(e => e.Mtlrate).HasColumnName("mtlrate").HasPrecision(14, 2);
            builder.Property(e => e.Mtlamt).HasColumnName("mtlamt").HasPrecision(14, 2);
            builder.Property(e => e.Lcamount).HasColumnName("lcamount").HasPrecision(14, 2);
            builder.Property(e => e.Fcamount).HasColumnName("fcamount").HasPrecision(14, 2);
            builder.Property(e => e.Plqty).HasColumnName("plqty").HasPrecision(14, 2);
            builder.Property(e => e.Plamt).HasColumnName("plamt").HasPrecision(14, 2);
            builder.Property(e => e.Trackdate).HasColumnName("trackdate");
            builder.Property(e => e.Gbatchno).HasColumnName("gbatchno").HasMaxLength(10).IsUnicode(false);
            builder.Property(e => e.Drcr).HasColumnName("drcr").HasMaxLength(2).IsUnicode(false);
            builder.Property(e => e.Mdrcr).HasColumnName("mdrcr").HasMaxLength(2).IsUnicode(false);
            builder.Property(e => e.Mtltype).HasColumnName("mtltype").HasMaxLength(1).IsUnicode(false);
            builder.Property(e => e.Currcode).HasColumnName("currcode").HasMaxLength(3).IsUnicode(false);
            builder.Property(e => e.Currrate).HasColumnName("currrate").HasPrecision(14, 5);
            builder.Property(e => e.Amountlc).HasColumnName("amountlc").HasPrecision(14, 2);
            builder.Property(e => e.Orderno).HasColumnName("orderno");
            builder.Property(e => e.Mkgamtlc).HasColumnName("mkgamtlc").HasPrecision(14, 2);
            builder.Property(e => e.Mtlamtlc).HasColumnName("mtlamtlc").HasPrecision(14, 2);
            builder.Property(e => e.Totalamtlc).HasColumnName("totalamtlc").HasPrecision(14, 2);
            builder.Property(e => e.Karat).HasColumnName("karat").HasMaxLength(2).IsUnicode(false);
            builder.Property(e => e.Stnqty).HasColumnName("stnqty").HasPrecision(14, 2);
            builder.Property(e => e.Taxamt).HasColumnName("taxamt").HasPrecision(14, 2);
            builder.Property(e => e.Gtotalamt).HasColumnName("gtotalamt").HasPrecision(14, 2);
            builder.Property(e => e.Taxableamt).HasColumnName("taxableamt").HasPrecision(14, 2);
            builder.Property(e => e.Fixunfix).HasColumnName("fixunfix").HasMaxLength(55).IsUnicode(false);
            builder.Property(e => e.Impexptype).HasColumnName("impexptype").HasMaxLength(55).IsUnicode(false);
            builder.Property(e => e.Partytrn).HasColumnName("partytrn").HasMaxLength(55).IsUnicode(false);
            builder.Property(e => e.Itemcode).HasColumnName("itemcode").HasMaxLength(55).IsUnicode(false);
            builder.Property(e => e.Totnetamtfc).HasColumnName("totnetamtfc").HasPrecision(14, 2);
            builder.Property(e => e.Mkgamtfc).HasColumnName("mkgamtfc").HasPrecision(14, 2);
            builder.Property(e => e.Mtlamtfc).HasColumnName("mtlamtfc").HasPrecision(14, 2);
            builder.Property(e => e.Taxamtfc).HasColumnName("taxamtfc").HasPrecision(14, 2);
            builder.Property(e => e.Totalamtfc).HasColumnName("totalamtfc").HasPrecision(14, 2);
            builder.Property(e => e.Amountfc).HasColumnName("amountfc").HasPrecision(14, 2);
            builder.Property(e => e.Stnamtfc).HasColumnName("stnamtfc").HasPrecision(14, 2);
            builder.Property(e => e.Currlc).HasColumnName("currlc").HasMaxLength(3).IsUnicode(false);
            builder.Property(e => e.Stnamt).HasColumnName("stnamt").HasPrecision(14, 2);
            builder.Property(e => e.Mtlratefc).HasColumnName("mtlratefc").HasPrecision(14, 2);
            builder.Property(e => e.Gozrate).HasColumnName("gozrate").HasPrecision(14, 2);
            builder.Property(e => e.Stimestamp).HasColumnName("stimestamp").HasMaxLength(55).IsUnicode(false);
            builder.Property(e => e.Rcmtaxableamt).HasColumnName("rcmtaxableamt").HasPrecision(14, 2);
            builder.Property(e => e.Mkgtaxableamt).HasColumnName("mkgtaxableamt").HasPrecision(14, 2);
            builder.Property(e => e.Zrotaxableamt).HasColumnName("zrotaxableamt").HasPrecision(14, 2);
            builder.Property(e => e.Exmtaxableamt).HasColumnName("exmtaxableamt").HasPrecision(14, 2);
            builder.Property(e => e.Rcmtaxamt).HasColumnName("rcmtaxamt").HasPrecision(14, 2);
            builder.Property(e => e.Mkgtaxamt).HasColumnName("mkgtaxamt").HasPrecision(14, 2);
            builder.Property(e => e.Rcmtotalamt).HasColumnName("rcmtotalamt").HasPrecision(14, 2);
            builder.Property(e => e.Mkgtotalamt).HasColumnName("mkgtotalamt").HasPrecision(14, 2);
            builder.Property(e => e.Totgrqty).HasColumnName("totgrqty").HasPrecision(14, 2);
            builder.Property(e => e.Usdrate).HasColumnName("usdrate").HasPrecision(9, 5);
            builder.Property(e => e.Ozfactor).HasColumnName("ozfactor").HasPrecision(14, 5);
            builder.Property(e => e.Curr).HasColumnName("curr").HasMaxLength(3).IsUnicode(false);
            builder.Property(e => e.Mtltaxamt).HasColumnName("mtltaxamt").HasPrecision(14, 2);
            builder.Property(e => e.Mkgtaxamt2).HasColumnName("mkgtaxamt2").HasPrecision(14, 2);
            builder.Property(e => e.Mkgtaxrate).HasColumnName("mkgtaxrate").HasPrecision(14, 2);
            builder.Property(e => e.Ozrate).HasColumnName("ozrate").HasPrecision(14, 2);
            builder.Property(e => e.Loccode).HasColumnName("loccode").HasMaxLength(55).IsUnicode(false);
            builder.Property(e => e.Usercode).HasColumnName("usercode").HasMaxLength(55).IsUnicode(false);
        }
    }
}
