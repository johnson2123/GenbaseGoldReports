using Dapper;
using GenbaseGoldReports.Application.Common.Interfaces;
using GenbaseGoldReports.Application.Features.Accounting.Dtos;
using MediatR;

namespace GenbaseGoldReports.Application.Features.Accounting.Queries.GetCurrencyReceiptByDocNo
{
    public class GetCurrencyReceiptByDocNoQueryHandler : IRequestHandler<GetCurrencyReceiptByDocNoQuery, CurrencyReceiptDetailDto?>
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public GetCurrencyReceiptByDocNoQueryHandler(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<CurrencyReceiptDetailDto?> Handle(GetCurrencyReceiptByDocNoQuery request, CancellationToken cancellationToken)
        {
            using var connection = _connectionFactory.CreateConnection();

            const string headerSql = """
            SELECT TOP 1
                ISNULL(c.brncode, 'HO') AS Brncode,
                ISNULL(c.divcode, 'DV01') AS Divcode,
                ISNULL(c.doctype, 'CRC') AS Doctype,
                ISNULL(c.DOCNO, 0) AS Docno,
                ISNULL(c.docdate, GETDATE()) AS Docdate,
                ISNULL(c.partycode, '') AS Partycode,
                ISNULL(c.partyname, ISNULL(a.acname, c.partycode)) AS Partyname,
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
            WHERE c.doctype = 'CRC' 
              AND c.DOCNO = @Docno 
              AND c.brncode = @Brncode;
            """;

            var header = await connection.QueryFirstOrDefaultAsync<CurrencyReceiptDetailDto>(headerSql, new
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
                ISNULL(d.paymode, 'Cash') AS Paymode,
                ISNULL(d.ddchno, '') AS Ddchno,
                d.ddchdate AS Ddchdate,
                ISNULL(d.ddchbank, '') AS Ddchbank,
                ISNULL(d.currcode, 'AED') AS Currcode,
                ISNULL(d.currrate, 1) AS Currrate,
                ISNULL(d.lcamount, 0) AS Lcamount,
                ISNULL(d.fcamount, 0) AS Fcamount,
                ISNULL(d.taxrate, 0) AS Taxrate,
                ISNULL(d.taxamt, 0) AS Taxamt,
                CASE 
                    WHEN ISNULL(d.lctotalamt, 0) > 0 THEN d.lctotalamt 
                    ELSE ISNULL(d.lcamount, 0) + ISNULL(d.taxamt, 0) 
                END AS Lctotalamt,
                ISNULL(d.lnarration, '') AS Lnarration
            FROM crcdet d
            LEFT JOIN accmst a ON a.accode = d.accode
            WHERE d.doctype = 'CRC' 
              AND d.DOCNO = @Docno 
              AND d.brncode = @Brncode
            ORDER BY d.slno;
            """;

            var lines = (await connection.QueryAsync<CurrencyReceiptLineDto>(linesSql, new
            {
                request.Docno,
                request.Brncode
            })).ToList();

            header.Lines = lines;
            return header;
        }
    }
}
