using GenbaseGoldReports.Domain.Entities.Purchases;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GenbaseGoldReports.Infrastructure.Persistence.Configurations.Application
{
    public class MpurConfiguration : IEntityTypeConfiguration<Mpur>
    {
        public void Configure(EntityTypeBuilder<Mpur> builder)
        {
            builder.ToTable("mpur");

            builder.HasKey(e => new { e.Brncode, e.Divcode, e.Doctype, e.Docno });

            builder.Property(e => e.Brncode).HasColumnName("brncode").HasMaxLength(4).IsUnicode(false);
            builder.Property(e => e.Divcode).HasColumnName("divcode").HasMaxLength(4).IsUnicode(false);
            builder.Property(e => e.Mdoctype).HasColumnName("mdoctype").HasMaxLength(3).IsUnicode(false);
            builder.Property(e => e.Sdoctype).HasColumnName("sdoctype").HasMaxLength(4).IsUnicode(false);
            builder.Property(e => e.Doctype).HasColumnName("doctype").HasMaxLength(6).IsUnicode(false);
            builder.Property(e => e.Docno).HasColumnName("DOCNO");
            builder.Property(e => e.Slno).HasColumnName("slno").HasMaxLength(6).IsUnicode(false);
            builder.Property(e => e.Partycode).HasColumnName("partycode").HasMaxLength(6).IsUnicode(false);
            builder.Property(e => e.Partyname).HasColumnName("partyname").HasMaxLength(55).IsUnicode(false);
            builder.Property(e => e.Curr).HasColumnName("curr").HasMaxLength(3).IsUnicode(false);
            builder.Property(e => e.Curr1).HasColumnName("curr1").HasMaxLength(3).IsUnicode(false);
            builder.Property(e => e.Currcode).HasColumnName("currcode").HasMaxLength(3).IsUnicode(false);
            builder.Property(e => e.Currrate).HasColumnName("currrate").HasPrecision(14, 5);
            builder.Property(e => e.Totgrossamt).HasColumnName("totgrossamt").HasPrecision(16, 4);
            builder.Property(e => e.Docdate).HasColumnName("docdate").HasColumnType("datetime");

            builder.Property(e => e.Recamtbc1).HasColumnName("recamtbc1").HasPrecision(16, 4);
            builder.Property(e => e.Recamtbc2).HasColumnName("recamtbc2").HasPrecision(16, 4);
            builder.Property(e => e.Recamtbc3).HasColumnName("recamtbc3").HasPrecision(16, 4);
            builder.Property(e => e.Recamtbc4).HasColumnName("recamtbc4").HasPrecision(16, 4);
            builder.Property(e => e.Recamtbc5).HasColumnName("recamtbc5").HasPrecision(16, 4);
            builder.Property(e => e.Recacc1).HasColumnName("recacc1").HasMaxLength(6).IsUnicode(false);
            builder.Property(e => e.Recacc2).HasColumnName("recacc2").HasMaxLength(6).IsUnicode(false);
            builder.Property(e => e.Recacc3).HasColumnName("recacc3").HasMaxLength(6).IsUnicode(false);
            builder.Property(e => e.Recacc4).HasColumnName("recacc4").HasMaxLength(6).IsUnicode(false);
            builder.Property(e => e.Recacc5).HasColumnName("recacc5").HasMaxLength(6).IsUnicode(false);
            builder.Property(e => e.Recamtfc1).HasColumnName("recamtfc1").HasPrecision(16, 4);
            builder.Property(e => e.Recamtfc2).HasColumnName("recamtfc2").HasPrecision(16, 4);
            builder.Property(e => e.Recamtfc3).HasColumnName("recamtfc3").HasPrecision(16, 4);
            builder.Property(e => e.Recamtfc4).HasColumnName("recamtfc4").HasPrecision(16, 4);
            builder.Property(e => e.Recamtfc5).HasColumnName("recamtfc5").HasPrecision(16, 4);
            builder.Property(e => e.Totnetamtfc).HasColumnName("totnetamtfc").HasPrecision(16, 4);
            builder.Property(e => e.Totnetamtbc).HasColumnName("totnetamtbc").HasPrecision(16, 4);
            builder.Property(e => e.Reccurrrate1).HasColumnName("reccurrrate1").HasPrecision(16, 4);
            builder.Property(e => e.Reccurrrate2).HasColumnName("reccurrrate2").HasPrecision(16, 4);
            builder.Property(e => e.Reccurrrate3).HasColumnName("reccurrrate3").HasPrecision(16, 4);
            builder.Property(e => e.Reccurrrate4).HasColumnName("reccurrrate4").HasPrecision(16, 4);
            builder.Property(e => e.Reccurrrate).HasColumnName("reccurrrate").HasPrecision(16, 4);

            builder.Property(e => e.Totalrec).HasColumnName("totalrec").HasPrecision(14, 2);
            builder.Property(e => e.Cashrec).HasColumnName("cashrec").HasPrecision(14, 2);
            builder.Property(e => e.Visarec).HasColumnName("visarec").HasPrecision(14, 2);
            builder.Property(e => e.Mastrec).HasColumnName("mastrec").HasPrecision(14, 2);
            builder.Property(e => e.Amtdue).HasColumnName("amtdue").HasPrecision(14, 2);
            builder.Property(e => e.Balamt).HasColumnName("balamt").HasPrecision(14, 2);
            builder.Property(e => e.Cash).HasColumnName("cash").HasPrecision(14, 2);
            builder.Property(e => e.Roundamt).HasColumnName("roundamt").HasPrecision(14, 2);

            builder.Property(e => e.Addr1).HasColumnName("addr1").HasMaxLength(55).IsUnicode(false);
            builder.Property(e => e.Narration).HasColumnName("narration").HasMaxLength(150).IsUnicode(false);
            builder.Property(e => e.Mtltype).HasColumnName("mtltype").HasMaxLength(4).IsUnicode(false);
            builder.Property(e => e.Ratetype).HasColumnName("ratetype").HasMaxLength(6).IsUnicode(false);
            builder.Property(e => e.Gsrate).HasColumnName("gsrate").HasPrecision(14, 2);
            builder.Property(e => e.Gramrate).HasColumnName("gramrate").HasPrecision(14, 7);
            builder.Property(e => e.Sman).HasColumnName("sman").HasMaxLength(4).IsUnicode(false);
            builder.Property(e => e.Totamtfc).HasColumnName("totamtfc").HasPrecision(14, 2);
            builder.Property(e => e.Totgrqty).HasColumnName("totgrqty").HasPrecision(14, 2);
            builder.Property(e => e.Totpuqty).HasColumnName("totpuqty").HasPrecision(14, 2);
            builder.Property(e => e.Hnarration).HasColumnName("hnarration").HasMaxLength(255).IsUnicode(false);
            builder.Property(e => e.Amtpaid).HasColumnName("amtpaid").HasPrecision(14, 2);
            builder.Property(e => e.Refaccode).HasColumnName("refaccode").HasMaxLength(6).IsUnicode(false);
            builder.Property(e => e.Refdocno).HasColumnName("refdocno").HasMaxLength(8).IsUnicode(false);
            builder.Property(e => e.Totdedamtfc).HasColumnName("totdedamtfc").HasPrecision(14, 2);
            builder.Property(e => e.Totaddamtfc).HasColumnName("totaddamtfc").HasPrecision(14, 2);
            builder.Property(e => e.Refcharges).HasColumnName("refcharges").HasPrecision(14, 2);
            builder.Property(e => e.Stkcode1).HasColumnName("stkcode1").HasMaxLength(55).IsUnicode(false);
            builder.Property(e => e.Grqty1).HasColumnName("grqty1").HasPrecision(14, 2);
            builder.Property(e => e.Purity1).HasColumnName("purity1").HasPrecision(14, 2);
            builder.Property(e => e.Puqty1).HasColumnName("puqty1").HasPrecision(14, 2);
            builder.Property(e => e.Mpydocno).HasColumnName("mpydocno").HasMaxLength(8).IsUnicode(false);
            builder.Property(e => e.Totpcs).HasColumnName("totpcs").HasPrecision(14, 2);
            builder.Property(e => e.Pieces).HasColumnName("pieces").HasPrecision(14, 2);
            builder.Property(e => e.Totmkgamt).HasColumnName("totmkgamt").HasPrecision(14, 2);
            builder.Property(e => e.Totalamt).HasColumnName("totalamt").HasPrecision(14, 2);
            builder.Property(e => e.Gozrate).HasColumnName("gozrate").HasPrecision(14, 2);
            builder.Property(e => e.Totgtotalamt).HasColumnName("totgtotalamt").HasPrecision(14, 2);
            builder.Property(e => e.Tottaxamt).HasColumnName("tottaxamt").HasPrecision(14, 2);
            builder.Property(e => e.Taxableamt).HasColumnName("taxableamt").HasPrecision(14, 2);
            builder.Property(e => e.Partyamount).HasColumnName("partyamount").HasPrecision(14, 2);
            builder.Property(e => e.Fixunfix).HasColumnName("fixunfix").HasMaxLength(10).IsUnicode(false);
            builder.Property(e => e.Partytrn).HasColumnName("partytrn").HasMaxLength(55).IsUnicode(false);
            builder.Property(e => e.Taxamt).HasColumnName("taxamt").HasPrecision(14, 2);
            builder.Property(e => e.Docrefno).HasColumnName("docrefno").HasMaxLength(12).IsUnicode(false);
            builder.Property(e => e.Docrefdate).HasColumnName("docrefdate").HasMaxLength(12).IsUnicode(false);
            builder.Property(e => e.Refdocdate).HasColumnName("refdocdate").HasMaxLength(55).IsUnicode(false);
            builder.Property(e => e.Custloccode).HasColumnName("custloccode").HasMaxLength(55).IsUnicode(false);
            builder.Property(e => e.Impexptype).HasColumnName("impexptype").HasMaxLength(6).IsUnicode(false);
            builder.Property(e => e.Stnamt).HasColumnName("stnamt").HasPrecision(14, 2);
            builder.Property(e => e.Usdrate).HasColumnName("usdrate").HasPrecision(9, 5);
            builder.Property(e => e.Premiumamount).HasColumnName("premiumamount").HasPrecision(14, 2);
            builder.Property(e => e.Discountamount).HasColumnName("discountamount").HasPrecision(14, 2);
            builder.Property(e => e.Premiumperc).HasColumnName("premiumperc").HasPrecision(14, 2);
            builder.Property(e => e.Discountperc).HasColumnName("discountperc").HasPrecision(14, 2);
            builder.Property(e => e.Ozfactor).HasColumnName("ozfactor").HasPrecision(14, 5);
            builder.Property(e => e.Stimestamp).HasColumnName("stimestamp").HasMaxLength(55).IsUnicode(false);
            builder.Property(e => e.Custname).HasColumnName("custname").HasMaxLength(55).IsUnicode(false);
            builder.Property(e => e.Bankorparty).HasColumnName("bankorparty").HasMaxLength(1).IsUnicode(false);
            builder.Property(e => e.Currfc).HasColumnName("currfc").HasMaxLength(3).IsUnicode(false);
            builder.Property(e => e.Gramratefc).HasColumnName("gramratefc").HasPrecision(14, 7);
            builder.Property(e => e.Partyamountfc).HasColumnName("partyamountfc").HasPrecision(14, 2);
            builder.Property(e => e.Lccurr).HasColumnName("lccurr").HasMaxLength(3).IsUnicode(false);
            builder.Property(e => e.Premusdrate).HasColumnName("premusdrate").HasPrecision(14, 2);
            builder.Property(e => e.Custmobile).HasColumnName("custmobile").HasMaxLength(55).IsUnicode(false);
            builder.Property(e => e.Isscrap).HasColumnName("isscrap");
            builder.Property(e => e.Ispurityupdated).HasColumnName("ispurityupdated");
            builder.Property(e => e.Goldamt).HasColumnName("goldamt").HasPrecision(14, 2);
            builder.Property(e => e.Dscperc).HasColumnName("dscperc").HasPrecision(14, 2);
            builder.Property(e => e.Prmperc).HasColumnName("prmperc").HasPrecision(14, 2);
            builder.Property(e => e.Rcmtaxableamt).HasColumnName("rcmtaxableamt").HasPrecision(14, 2);
            builder.Property(e => e.Rcmtaxamt).HasColumnName("rcmtaxamt").HasPrecision(14, 2);
            builder.Property(e => e.Rcmtotalamt).HasColumnName("rcmtotalamt").HasPrecision(14, 2);
            builder.Property(e => e.Mkgtaxableamt).HasColumnName("mkgtaxableamt").HasPrecision(14, 2);
            builder.Property(e => e.Mkgtaxamt).HasColumnName("mkgtaxamt").HasPrecision(14, 2);
            builder.Property(e => e.Mkgtotalamt).HasColumnName("mkgtotalamt").HasPrecision(14, 2);
            builder.Property(e => e.Zrotaxableamt).HasColumnName("zrotaxableamt").HasPrecision(14, 2);
            builder.Property(e => e.Exmtaxableamt).HasColumnName("exmtaxableamt").HasPrecision(14, 2);
            builder.Property(e => e.Totaltaxableamt).HasColumnName("totaltaxableamt").HasPrecision(14, 2);
            builder.Property(e => e.Totaltaxamt).HasColumnName("totaltaxamt").HasPrecision(14, 2);
            builder.Property(e => e.Totalamount).HasColumnName("totalamount").HasPrecision(14, 2);
            builder.Property(e => e.Totalmtlamt).HasColumnName("totalmtlamt").HasPrecision(14, 2);
            builder.Property(e => e.Totalpartyamt).HasColumnName("totalpartyamt").HasPrecision(14, 2);
            builder.Property(e => e.Gtotalamt).HasColumnName("gtotalamt").HasPrecision(14, 2);
            builder.Property(e => e.Makingvalue).HasColumnName("makingvalue").HasPrecision(14, 2);
            builder.Property(e => e.Metalplusmaking).HasColumnName("metalplusmaking").HasPrecision(14, 2);
            builder.Property(e => e.Totalvat).HasColumnName("totalvat").HasPrecision(14, 2);
            builder.Property(e => e.Makingplusmakingvat).HasColumnName("makingplusmakingvat").HasPrecision(14, 2);
            builder.Property(e => e.Invoicetotalbeforercm).HasColumnName("invoicetotalbeforercm").HasPrecision(14, 2);
            builder.Property(e => e.Ratetype2).HasColumnName("ratetype2").HasMaxLength(4).IsUnicode(false);
            builder.Property(e => e.Placesupply).HasColumnName("placesupply").HasMaxLength(55).IsUnicode(false);
            builder.Property(e => e.Basecurr).HasColumnName("basecurr").HasMaxLength(3).IsUnicode(false);
            builder.Property(e => e.Discountamountlc).HasColumnName("discountamountlc").HasPrecision(14, 2);
            builder.Property(e => e.Partyamountlc).HasColumnName("partyamountlc").HasPrecision(14, 2);
            builder.Property(e => e.Totalmetalamountfc).HasColumnName("totalmetalamountfc").HasPrecision(14, 2);
            builder.Property(e => e.Totalmetalamount).HasColumnName("totalmetalamount").HasPrecision(14, 2);
            builder.Property(e => e.Totalmakingamountfc).HasColumnName("totalmakingamountfc").HasPrecision(14, 2);
            builder.Property(e => e.Totalmakingamount).HasColumnName("totalmakingamount").HasPrecision(14, 2);
            builder.Property(e => e.Premiumamountfc).HasColumnName("premiumamountfc").HasPrecision(14, 2);
            builder.Property(e => e.Discountamountfc).HasColumnName("discountamountfc").HasPrecision(14, 2);
            builder.Property(e => e.Rate).HasColumnName("rate").HasPrecision(14, 2);
            builder.Property(e => e.Printhedgingdoc).HasColumnName("printhedgingdoc");
            builder.Property(e => e.Creditdays).HasColumnName("creditdays").HasPrecision(14, 2);
            builder.Property(e => e.Mkggrossamt).HasColumnName("mkggrossamt").HasPrecision(14, 2);
            builder.Property(e => e.Ishedging).HasColumnName("ishedging");
            builder.Property(e => e.Autohedgingdocno).HasColumnName("autohedgingdocno");
            builder.Property(e => e.Printpdf).HasColumnName("printpdf");
            builder.Property(e => e.Totalvatamount).HasColumnName("totalvatamount").HasPrecision(14, 2);
            builder.Property(e => e.Totalvatamountfc).HasColumnName("totalvatamountfc").HasPrecision(14, 2);
            builder.Property(e => e.Mtltaxamt).HasColumnName("mtltaxamt").HasPrecision(14, 2);
            builder.Property(e => e.Vatonmaking).HasColumnName("vatonmaking").HasPrecision(14, 2);
            builder.Property(e => e.Hideheading).HasColumnName("hideheading");
            builder.Property(e => e.Stksubcode).HasColumnName("stksubcode").HasMaxLength(55).IsUnicode(false);
            builder.Property(e => e.Loccode).HasColumnName("loccode").HasMaxLength(55).IsUnicode(false);
            builder.Property(e => e.Usercode).HasColumnName("usercode").HasMaxLength(55).IsUnicode(false);

            builder.HasMany(e => e.Details)
                .WithOne(d => d.Header)
                .HasForeignKey(d => new { d.Brncode, d.Divcode, d.Doctype, d.Docno })
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
