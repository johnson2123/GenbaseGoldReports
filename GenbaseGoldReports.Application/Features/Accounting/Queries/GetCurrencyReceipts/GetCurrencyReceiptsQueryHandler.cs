using Dapper;
using GenbaseGoldReports.Application.Common.Interfaces;
using GenbaseGoldReports.Application.Common.Models;
using GenbaseGoldReports.Application.Features.Accounting.Dtos;
using MediatR;
using System.Text;

namespace GenbaseGoldReports.Application.Features.Accounting.Queries.GetCurrencyReceipts
{
    public class GetCurrencyReceiptsQueryHandler : IRequestHandler<GetCurrencyReceiptsQuery, CurrencyReceiptsLedgerResponse>
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public GetCurrencyReceiptsQueryHandler(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<CurrencyReceiptsLedgerResponse> Handle(GetCurrencyReceiptsQuery request, CancellationToken cancellationToken)
        {
            using var connection = _connectionFactory.CreateConnection();

            var whereClause = new StringBuilder("WHERE c.doctype = 'CRC'");
            var parameters = new DynamicParameters();

            if (!string.IsNullOrWhiteSpace(request.Brncode))
            {
                whereClause.Append(" AND c.brncode = @Brncode");
                parameters.Add("Brncode", request.Brncode);
            }

            if (request.FromDate.HasValue)
            {
                whereClause.Append(" AND c.docdate >= @FromDate");
                parameters.Add("FromDate", request.FromDate.Value.Date);
            }

            if (request.ToDate.HasValue)
            {
                whereClause.Append(" AND c.docdate < @ToDate");
                parameters.Add("ToDate", request.ToDate.Value.Date.AddDays(1));
            }

            if (!string.IsNullOrWhiteSpace(request.SearchTerm))
            {
                whereClause.Append(" AND (c.partyname LIKE @Search OR c.partycode LIKE @Search OR a.acname LIKE @Search OR c.hnarration LIKE @Search OR CAST(c.DOCNO AS VARCHAR) LIKE @Search)");
                parameters.Add("Search", $"%{request.SearchTerm}%");
            }

            parameters.Add("Offset", (request.PageNumber - 1) * request.PageSize);
            parameters.Add("PageSize", request.PageSize);

            var sql = $@"
            -- 1. KPI Summary Aggregations
            SELECT 
                COUNT(1) AS TotalVouchersCount,
                ISNULL(SUM(c.totnetamtbc), 0.0) AS TotalCollectedAmount,
                ISNULL(SUM(c.taxamt2), 0.0) AS TotalVatAmount,
                ISNULL(SUM(CASE WHEN ISNULL(c.gtotnetamtbc, 0) > 0 THEN c.gtotnetamtbc ELSE ISNULL(c.totnetamtbc, 0) + ISNULL(c.taxamt2, 0) END), 0.0) AS TotalGrossAmount
            FROM crc c
            LEFT JOIN accmst a ON a.accode = c.partycode
            {whereClause};

            -- 2. Total Count for Pagination
            SELECT COUNT(1) 
            FROM crc c
            LEFT JOIN accmst a ON a.accode = c.partycode
            {whereClause};

            -- 3. Paged Records
            SELECT
                ISNULL(c.brncode, 'HO') AS Brncode,
                ISNULL(c.divcode, 'DV01') AS Divcode,
                ISNULL(c.doctype, 'CRC') AS Doctype,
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
            FROM crc c
            LEFT JOIN accmst a ON a.accode = c.partycode
            {whereClause}
            ORDER BY c.docdate DESC, c.DOCNO DESC
            OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;
        ";

            using var multi = await connection.QueryMultipleAsync(sql, parameters);

            var kpiSummary = await multi.ReadFirstOrDefaultAsync<CurrencyReceiptsSummaryKpiDto>()
                ?? new CurrencyReceiptsSummaryKpiDto(0, 0, 0, 0);

            var totalCount = await multi.ReadFirstAsync<int>();

            var items = (await multi.ReadAsync<CurrencyReceiptListDto>()).AsList();

            var pagedResult = new PagedResult<CurrencyReceiptListDto>(
                items,
                totalCount,
                request.PageNumber,
                request.PageSize
            );

            return new CurrencyReceiptsLedgerResponse(pagedResult, kpiSummary);
        }
    }
}
