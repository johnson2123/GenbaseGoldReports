using Dapper;
using GenbaseGoldReports.Application.Common.Interfaces;
using GenbaseGoldReports.Application.Features.Accounting.Dtos;
using MediatR;

namespace GenbaseGoldReports.Application.Features.Accounting.Queries.GetCurrencyPayments
{
    public class GetCurrencyPaymentsQueryHandler : IRequestHandler<GetCurrencyPaymentsQuery, List<CurrencyPaymentListDto>>
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public GetCurrencyPaymentsQueryHandler(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<List<CurrencyPaymentListDto>> Handle(GetCurrencyPaymentsQuery request, CancellationToken cancellationToken)
        {
            using var connection = _connectionFactory.CreateConnection();

            const string sql = """
            SELECT
                ISNULL(c.brncode, 'HO') AS Brncode,
                ISNULL(c.divcode, 'DV01') AS Divcode,
                ISNULL(c.doctype, 'CPY') AS Doctype,
                ISNULL(c.DOCNO, 0) AS Docno,
                ISNULL(c.docdate, GETDATE()) AS Docdate,
                ISNULL(c.partycode, '') AS Partycode,
                ISNULL(c.partyname, ISNULL(a.acname, '')) AS Partyname,
                ISNULL(c.currcode, 'AED') AS Currcode,
                ISNULL(c.currrate, 1) AS Currrate,
                ISNULL(c.totnetamtbc, 0) AS Totnetamtbc,
                ISNULL(c.taxamt2, 0) AS Taxamt2,
                CASE 
                    WHEN ISNULL(c.gtotnetamtbc, 0) > 0 THEN c.gtotnetamtbc 
                    ELSE ISNULL(c.totnetamtbc, 0) + ISNULL(c.taxamt2, 0) 
                END AS Gtotnetamtbc,
                ISNULL(c.hnarration, '') AS Hnarration,
                ISNULL(c.reference, '') AS Reference
            FROM cpy c
            LEFT JOIN accmst a ON a.accode = c.partycode
            WHERE c.doctype = 'CPY'
              AND (@Brncode IS NULL OR @Brncode = '' OR c.brncode = @Brncode)
              AND (@FromDate IS NULL OR c.docdate >= @FromDate)
              AND (@ToDate IS NULL OR c.docdate < DATEADD(day, 1, @ToDate))
              AND (
                  @Search IS NULL OR @Search = ''
                  OR CAST(c.DOCNO AS varchar(20)) LIKE '%' + @Search + '%'
                  OR c.partycode LIKE '%' + @Search + '%'
                  OR c.partyname LIKE '%' + @Search + '%'
                  OR a.acname LIKE '%' + @Search + '%'
                  OR c.hnarration LIKE '%' + @Search + '%'
              )
            ORDER BY c.docdate DESC, c.DOCNO DESC;
            """;

            var result = await connection.QueryAsync<CurrencyPaymentListDto>(sql, new
            {
                request.Brncode,
                FromDate = request.FromDate?.Date,
                ToDate = request.ToDate?.Date,
                request.Search
            });

            return result.ToList();
        }
    }
}
