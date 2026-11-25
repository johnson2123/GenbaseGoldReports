using Dapper;
using GenbaseGoldReports.Application.Common.Interfaces;
using MediatR;

namespace GenbaseGoldReports.Application.Features.Purchases.Queries.GetMetalPurchaseFixingById
{
    public class GetMetalPurchaseFixingByIdQueryHandler : IRequestHandler<GetMetalPurchaseFixingByIdQuery, MetalPurchaseFixingDetailsDto?>
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public GetMetalPurchaseFixingByIdQueryHandler(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<MetalPurchaseFixingDetailsDto?> Handle(GetMetalPurchaseFixingByIdQuery request, CancellationToken cancellationToken)
        {
            using var connection = _connectionFactory.CreateConnection();

            const string headerSql = @"
            SELECT TOP 1
                brncode AS Brncode,
                divcode AS Divcode,
                doctype AS Doctype,
                DOCNO AS Docno,
                docdate AS Docdate,
                stimestamp AS Stimestamp,
                partycode AS Partycode,
                partyname AS Partyname,
                partytrn AS Partytrn,
                addr1 AS Addr1,
                sman AS Sman,
                ratetype AS Ratetype,
                ISNULL(gozrate, 0.0) AS Gozrate,
                ISNULL(usdrate, 0.0) AS Usdrate,
                ISNULL(gramrate, 0.0) AS Gramrate,
                curr AS Curr,
                ISNULL(currrate, 1.0) AS Currrate,
                fixunfix AS Fixunfix,
                impexptype AS Impexptype,
                ISNULL(totgrqty, 0.0) AS Totgrqty,
                ISNULL(totpuqty, 0.0) AS Totpuqty,
                ISNULL(totalmtlamt, 0.0) AS Totalmtlamt,
                ISNULL(totaltaxamt, 0.0) AS Totaltaxamt,
                ISNULL(mtltaxamt, 0.0) AS Mtltaxamt,
                ISNULL(totgrossamt, 0.0) AS Totgrossamt,
                ISNULL(partyamount, 0.0) AS Partyamount,
                ISNULL(premiumperc, 0.0) AS Premiumperc,
                ISNULL(premiumamount, 0.0) AS Premiumamount,
                ISNULL(discountperc, 0.0) AS Discountperc,
                ISNULL(discountamount, 0.0) AS Discountamount,
                ISNULL(ishedging, 0) AS Ishedging,
                ISNULL(autohedgingdocno, 0) AS Autohedgingdocno,
                refdocno AS Refdocno,
                narration AS Narration
            FROM mpuf
            WHERE DOCNO = @Docno
              AND (@Doctype IS NULL OR doctype = @Doctype)
            ORDER BY docdate DESC;";

            var header = await connection.QueryFirstOrDefaultAsync<MetalPurchaseFixingDetailsDto>(
                headerSql,
                new { request.Docno, request.Doctype });

            if (header == null) return null;

            const string linesSql = @"
            SELECT 
                slno AS Slno,
                stkcode AS Stkcode,
                stksubcode AS Stksubcode,
                itemcode AS Itemcode,
                ISNULL(pieces, 0) AS Pieces,
                ISNULL(grqty, 0.0) AS Grqty,
                ISNULL(apurity, 0.0) AS Apurity,
                ISNULL(puqty, 0.0) AS Puqty,
                ISNULL(mtlrate, 0.0) AS Mtlrate,
                ISNULL(mtlamt, 0.0) AS Mtlamt,
                ISNULL(mtltaxamt, 0.0) AS Mtltaxamt,
                ISNULL(taxamt, 0.0) AS Taxamt,
                ISNULL(totalamt, 0.0) AS Totalamt
            FROM mpufdet
            WHERE brncode = @Brncode 
              AND divcode = @Divcode 
              AND doctype = @Doctype 
              AND DOCNO = @Docno
            ORDER BY slno ASC;";

            var lines = (await connection.QueryAsync<MetalPurchaseFixingDetailLineDto>(linesSql, new
            {
                header.Brncode,
                header.Divcode,
                header.Doctype,
                header.Docno
            })).AsList();

            return header with { Lines = lines };
        }
    }
}
