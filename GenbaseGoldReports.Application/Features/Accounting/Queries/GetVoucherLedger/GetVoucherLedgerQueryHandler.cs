using Dapper;
using GenbaseGoldReports.Application.Common.Interfaces;
using MediatR;

namespace GenbaseGoldReports.Application.Features.Accounting.Queries.GetVoucherLedger
{
    public class GetVoucherLedgerQueryHandler : IRequestHandler<GetVoucherLedgerQuery, VoucherLedgerDto>
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public GetVoucherLedgerQueryHandler(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<VoucherLedgerDto> Handle(GetVoucherLedgerQuery request, CancellationToken cancellationToken)
        {
            const string sql = """
            SELECT
                l.brncode AS Brncode,
                l.accode AS Accode,
                ISNULL(a.acname, l.accode) AS AccountName,
                ISNULL(l.lccurr, 'AED') AS LcCurr,
                CASE WHEN ISNULL(l.lcamount, 0) < 0 THEN ABS(l.lcamount) ELSE 0 END AS DebitAmount,
                CASE WHEN ISNULL(l.lcamount, 0) > 0 THEN l.lcamount ELSE 0 END AS CreditAmount,
                ISNULL(l.fccurr, 'AED') AS FcCurr,
                CASE WHEN ISNULL(l.fcamount, 0) < 0 THEN ABS(l.fcamount) ELSE 0 END AS DebitFc,
                CASE WHEN ISNULL(l.fcamount, 0) > 0 THEN l.fcamount ELSE 0 END AS CreditFc,
                CASE WHEN ISNULL(l.mtlqty, 0) < 0 THEN ABS(l.mtlqty) ELSE 0 END AS DebitQty,
                CASE WHEN ISNULL(l.mtlqty, 0) > 0 THEN l.mtlqty ELSE 0 END AS CreditQty,
                l.docdate AS Docdate
            FROM ledgertran l
            LEFT JOIN accmst a ON a.accode = l.accode
            WHERE l.brncode = @Brncode
              AND l.doctype = @Doctype
              AND l.DOCNO = @Docno
            ORDER BY l.slno, l.slno3
            """;

            using var conn = _connectionFactory.CreateConnection();
            var rows = (await conn.QueryAsync<VoucherLedgerRow>(
                new CommandDefinition(sql, new
                {
                    Brncode = request.Brncode,
                    Doctype = request.Doctype.Trim().ToUpper(),
                    Docno = request.Docno
                }, cancellationToken: cancellationToken))).ToList();

            var lines = rows.Select(r => new VoucherLedgerLineDto
            {
                Brncode = r.Brncode ?? string.Empty,
                Accode = r.Accode ?? string.Empty,
                AccountName = r.AccountName ?? string.Empty,
                LcCurr = r.LcCurr ?? "AED",
                DebitAmount = r.DebitAmount,
                CreditAmount = r.CreditAmount,
                FcCurr = r.FcCurr ?? "AED",
                DebitFc = r.DebitFc,
                CreditFc = r.CreditFc,
                DebitQty = r.DebitQty,
                CreditQty = r.CreditQty
            }).ToList();

            return new VoucherLedgerDto
            {
                Doctype = request.Doctype.Trim().ToUpper(),
                Docno = request.Docno,
                Docdate = rows.FirstOrDefault()?.Docdate,
                Lines = lines,
                TotalDebitAmount = lines.Sum(x => x.DebitAmount),
                TotalCreditAmount = lines.Sum(x => x.CreditAmount),
                TotalDebitFc = lines.Sum(x => x.DebitFc),
                TotalCreditFc = lines.Sum(x => x.CreditFc),
                TotalDebitQty = lines.Sum(x => x.DebitQty),
                TotalCreditQty = lines.Sum(x => x.CreditQty)
            };
        }

        private sealed class VoucherLedgerRow
        {
            public string? Brncode { get; init; }
            public string? Accode { get; init; }
            public string? AccountName { get; init; }
            public string? LcCurr { get; init; }
            public decimal DebitAmount { get; init; }
            public decimal CreditAmount { get; init; }
            public string? FcCurr { get; init; }
            public decimal DebitFc { get; init; }
            public decimal CreditFc { get; init; }
            public decimal DebitQty { get; init; }
            public decimal CreditQty { get; init; }
            public DateTime? Docdate { get; init; }
        }
    }
}
