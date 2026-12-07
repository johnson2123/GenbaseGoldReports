using GenbaseGoldReports.Application.Common.Models;
using GenbaseGoldReports.Application.Features.Accounting.Queries.GetVoucherLedger;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GenbaseGoldReports.Api.Controllers
{
    [Authorize]
    [Route("api/ledger")]
    public class LedgerController : BaseApiController
    {
        private readonly ISender _mediator;

        public LedgerController(ISender mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("{doctype}/{docno:int}")]
        [ProducesResponseType(typeof(ApiResponse<VoucherLedgerDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetVoucherLedger(
            string doctype,
            int docno,
            [FromQuery] string brncode = "HO",
            CancellationToken cancellationToken = default)
        {
            var result = await _mediator.Send(new GetVoucherLedgerQuery(doctype, docno, brncode), cancellationToken);
            return Ok(ApiResponse<VoucherLedgerDto>.Success(result, "Voucher ledger retrieved successfully."));
        }
    }
}
