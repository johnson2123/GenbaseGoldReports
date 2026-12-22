using Dapper;
using GenbaseGoldReports.Application.Common.Interfaces;
using GenbaseGoldReports.Application.Common.Models;
using GenbaseGoldReports.Application.Features.Accounting.Dtos;
using MediatR;
using System.Text;

namespace GenbaseGoldReports.Application.Features.Accounting.Queries.GetJournals
{
    public class GetJournalsQueryHandler : IRequestHandler<GetJournalsQuery, JournalsLedgerResponse>
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public GetJournalsQueryHandler(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<JournalsLedgerResponse> Handle(GetJournalsQuery request, CancellationToken cancellationToken)
        {
            using var connection = _connectionFactory.CreateConnection();

            var whereClause = new StringBuilder("WHERE j.doctype = 'JRV'");
            var parameters = new DynamicParameters();

            if (!string.IsNullOrWhiteSpace(request.Brncode))
            {
                whereClause.Append(" AND j.brncode = @Brncode");
                parameters.Add("Brncode", request.Brncode);
            }

            if (request.FromDate.HasValue)
            {
                whereClause.Append(" AND j.docdate >= @FromDate");
                parameters.Add("FromDate", request.FromDate.Value.Date);
            }

            if (request.ToDate.HasValue)
            {
                whereClause.Append(" AND j.docdate < @ToDate");
                parameters.Add("ToDate", request.ToDate.Value.Date.AddDays(1));
            }

            if (!string.IsNullOrWhiteSpace(request.SearchTerm))
            {
                whereClause.Append(@" AND (
                j.hnarration LIKE @Search 
                OR j.jobref LIKE @Search 
                OR CAST(j.DOCNO AS VARCHAR) LIKE @Search
                OR EXISTS (
                    SELECT 1 FROM journaldet jd 
                    LEFT JOIN accmst a ON a.accode = jd.accode
                    WHERE jd.brncode = j.brncode AND jd.doctype = j.doctype AND jd.DOCNO = j.DOCNO
                      AND (jd.accode LIKE @Search OR a.acname LIKE @Search OR jd.lnarration LIKE @Search)
                )
            )");
                parameters.Add("Search", $"%{request.SearchTerm}%");
            }

            parameters.Add("Offset", (request.PageNumber - 1) * request.PageSize);
            parameters.Add("PageSize", request.PageSize);

            var sql = $@"
        -- 1. KPI Aggregations
        SELECT 
            COUNT(1) AS TotalVouchersCount,
            ISNULL(SUM(j.totalamtdr), 0.0) AS TotalDebitAmount,
            ISNULL(SUM(j.totalamtcr), 0.0) AS TotalCreditAmount,
            ISNULL(SUM(metalSum.TotalPuqty), 0.0) AS TotalPureWeight
        FROM journal j
        OUTER APPLY (
            SELECT SUM(jd.puqty) AS TotalPuqty
            FROM journaldet jd
            WHERE jd.brncode = j.brncode AND jd.doctype = j.doctype AND jd.DOCNO = j.DOCNO AND jd.drcr = 'Dr'
        ) metalSum
        {whereClause};

        -- 2. Total Count for Pagination
        SELECT COUNT(1) 
        FROM journal j
        {whereClause};

        -- 3. Paged Records
        SELECT
            ISNULL(j.brncode, 'HO') AS Brncode,
            ISNULL(j.divcode, 'DV01') AS Divcode,
            ISNULL(j.doctype, 'JRV') AS Doctype,
            ISNULL(j.DOCNO, 0) AS Docno,
            ISNULL(j.docdate, GETDATE()) AS Docdate,
            ISNULL(j.currcode, 'AED') AS Currcode,
            ISNULL(j.currrate, 1) AS Currrate,
            ISNULL(j.totalamtdr, 0) AS Totalamtdr,
            ISNULL(j.totalamtcr, 0) AS Totalamtcr,
            ISNULL(j.diffamt, 0) AS Diffamt,
            ISNULL(j.lctotalamt, 0) AS Lctotalamt,
            ISNULL(metalSum.TotalPuqty, 0.0) AS Totpuqty,
            ISNULL(j.hnarration, '') AS Hnarration,
            ISNULL(j.jobref, '') AS Jobref,
            ISNULL(lineStats.LineCount, 0) AS LineCount
        FROM journal j
        OUTER APPLY (
            SELECT 
                COUNT(1) AS LineCount,
                SUM(CASE WHEN jd.drcr = 'Dr' THEN jd.puqty ELSE 0 END) AS TotalPuqty
            FROM journaldet jd
            WHERE jd.brncode = j.brncode AND jd.doctype = j.doctype AND jd.DOCNO = j.DOCNO
        ) lineStats
        OUTER APPLY (
            SELECT SUM(jd.puqty) AS TotalPuqty
            FROM journaldet jd
            WHERE jd.brncode = j.brncode AND jd.doctype = j.doctype AND jd.DOCNO = j.DOCNO AND jd.drcr = 'Dr'
        ) metalSum
        {whereClause}
        ORDER BY j.docdate DESC, j.DOCNO DESC
        OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;
        ";

            using var multi = await connection.QueryMultipleAsync(sql, parameters);

            var kpiSummary = await multi.ReadFirstOrDefaultAsync<JournalSummaryKpiDto>()
                ?? new JournalSummaryKpiDto(0, 0, 0, 0);

            var totalCount = await multi.ReadFirstAsync<int>();

            var items = (await multi.ReadAsync<JournalListDto>()).AsList();

            var pagedResult = new PagedResult<JournalListDto>(
                items,
                totalCount,
                request.PageNumber,
                request.PageSize
            );

            return new JournalsLedgerResponse(pagedResult, kpiSummary);
        }
    }
}
