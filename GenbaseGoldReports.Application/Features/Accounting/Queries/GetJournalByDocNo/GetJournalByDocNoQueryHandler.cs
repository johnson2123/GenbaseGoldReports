using Dapper;
using GenbaseGoldReports.Application.Common.Interfaces;
using GenbaseGoldReports.Application.Features.Accounting.Dtos;
using MediatR;

namespace GenbaseGoldReports.Application.Features.Accounting.Queries.GetJournalByDocNo
{
    public class GetJournalByDocNoQueryHandler : IRequestHandler<GetJournalByDocNoQuery, JournalDetailDto?>
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public GetJournalByDocNoQueryHandler(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<JournalDetailDto?> Handle(GetJournalByDocNoQuery request, CancellationToken cancellationToken)
        {
            using var connection = _connectionFactory.CreateConnection();

            const string headerSql = """
        SELECT TOP 1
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
            ISNULL(j.hnarration, '') AS Hnarration,
            ISNULL(j.jobref, '') AS Jobref
        FROM journal j
        WHERE j.doctype = 'JRV' 
          AND j.DOCNO = @Docno 
          AND j.brncode = @Brncode;
        """;

            var header = await connection.QueryFirstOrDefaultAsync<JournalDetailDto>(headerSql, new
            {
                request.Docno,
                request.Brncode
            });

            if (header is null) return null;

            const string linesSql = """
        SELECT
            ISNULL(d.slno, 0) AS Slno,
            ISNULL(d.accode, '') AS Accode,
            ISNULL(a.acname, d.accode) AS AccountName,
            ISNULL(d.drcr, 'Dr') AS Drcr,
            ISNULL(d.lcamount, 0) AS Lcamount,
            ISNULL(d.fcamount, 0) AS Fcamount,
            ISNULL(d.currcode, 'AED') AS Currcode,
            ISNULL(d.currrate, 1) AS Currrate,
            ISNULL(d.taxrate, 0) AS Taxrate,
            ISNULL(d.taxamt, 0) AS Taxamt,
            CASE 
                WHEN ISNULL(d.lctotalamt, 0) > 0 THEN d.lctotalamt 
                ELSE ISNULL(d.lcamount, 0) + ISNULL(d.taxamt, 0) 
            END AS Lctotalamt,
            ISNULL(d.mdrcr, 'Dr') AS Mdrcr,
            ISNULL(d.puqty, 0) AS Puqty,
            ISNULL(d.mtlcode, 'G') AS Mtlcode,
            ISNULL(d.mtltype, 'G') AS Mtltype,
            ISNULL(d.lnarration, '') AS Lnarration,
            ISNULL(d.partycode, '0') AS Partycode,
            ISNULL(ca.acname, d.partycode) AS ContraAccountName,
            ISNULL(d.jobref, '') AS Jobref
        FROM journaldet d
        LEFT JOIN accmst a ON a.accode = d.accode
        LEFT JOIN accmst ca ON ca.accode = d.partycode
        WHERE d.doctype = 'JRV' 
          AND d.DOCNO = @Docno 
          AND d.brncode = @Brncode
        ORDER BY d.slno;
        """;

            var lines = (await connection.QueryAsync<JournalLineDto>(linesSql, new
            {
                request.Docno,
                request.Brncode
            })).ToList();

            header.Lines = lines;
            return header;
        }
    }
}
