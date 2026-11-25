using Dapper;
using GenbaseGoldReports.Application.Common.Interfaces;
using MediatR;

namespace GenbaseGoldReports.Application.Features.Purchases.Queries.GetMetalPurchaseById
{
    public class GetMetalPurchaseByIdQueryHandler : IRequestHandler<GetMetalPurchaseByIdQuery, MetalPurchaseDetailsDto?>
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public GetMetalPurchaseByIdQueryHandler(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<MetalPurchaseDetailsDto?> Handle(GetMetalPurchaseByIdQuery request, CancellationToken cancellationToken)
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
                gozrate AS Gozrate,
                usdrate AS Usdrate,
                gramrate AS Gramrate,
                curr AS Curr,
                currrate AS Currrate,
                fixunfix AS Fixunfix,
                impexptype AS Impexptype,
                totpcs AS Totpcs,
                totgrqty AS Totgrqty,
                totpuqty AS Totpuqty,
                totmkgamt AS Totmkgamt,
                totalmtlamt AS Totalmtlamt,
                tottaxamt AS Tottaxamt,
                ISNULL(mkgtaxamt, 0.0) AS Mkgtaxamt,
                ISNULL(mtltaxamt, 0.0) AS Mtltaxamt,
                totgrossamt AS Totgrossamt,
                partyamount AS Partyamount,
                premiumperc AS Premiumperc,
                premiumamount AS Premiumamount,
                discountperc AS Discountperc,
                discountamount AS Discountamount,
                ISNULL(refcharges, 0.0) AS Additionalamount,
                ishedging AS Ishedging,
                autohedgingdocno AS Autohedgingdocno,
                refdocno AS Refdocno,
                narration AS Narration
            FROM mpur
            WHERE DOCNO = @Docno
              AND (@Doctype IS NULL OR doctype = @Doctype)
            ORDER BY docdate DESC;";

            var header = await connection.QueryFirstOrDefaultAsync<MetalPurchaseDetailsDto>(
                headerSql,
                new { request.Docno, request.Doctype });

            if (header == null) return null;

            const string linesSql = @"
            SELECT 
                slno AS Slno,
                stkcode AS Stkcode,
                stksubcode AS Stksubcode,
                pieces AS Pieces,
                grqty AS Grqty,
                apurity AS Apurity,
                puqty AS Puqty,
                mkgrate AS Mkgrate,
                mkgamt AS Mkgamt,
                mtlrate AS Mtlrate,
                mtlamt AS Mtlamt,
                mkgtaxamt AS Mkgtaxamt,
                mtltaxamt AS Mtltaxamt,
                taxamt AS Taxamt,
                totalamt AS Totalamt
            FROM mpurdet
            WHERE brncode = @Brncode 
              AND divcode = @Divcode 
              AND doctype = @Doctype 
              AND DOCNO = @Docno
            ORDER BY slno ASC;";

            var lines = (await connection.QueryAsync<MetalPurchaseDetailLineDto>(linesSql, new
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
