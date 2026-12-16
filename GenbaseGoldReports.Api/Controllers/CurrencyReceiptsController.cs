using GenbaseGoldReports.Application.Common.Models;
using GenbaseGoldReports.Application.Features.Accounting.Commands.CreateCurrencyReceipt;
using GenbaseGoldReports.Application.Features.Accounting.Commands.UpdateCurrencyReceipt;
using GenbaseGoldReports.Application.Features.Accounting.Dtos;
using GenbaseGoldReports.Application.Features.Accounting.Queries.GetCurrencyReceiptByDocNo;
using GenbaseGoldReports.Application.Features.Accounting.Queries.GetCurrencyReceipts;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GenbaseGoldReports.Api.Controllers
{
    [Authorize]
    [Route("api/accounting/currency-receipts")]
    public class CurrencyReceiptsController : BaseApiController
    {
        private readonly ISender _mediator;

        public CurrencyReceiptsController(ISender mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<CurrencyReceiptsLedgerResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetReceipts(
            [FromQuery] GetCurrencyReceiptsQuery query,
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(query, cancellationToken);
            return Ok(ApiResponse<CurrencyReceiptsLedgerResponse>.Success(result, "Currency receipts retrieved successfully."));
        }

        [HttpGet("{docno:int}")]
        [ProducesResponseType(typeof(ApiResponse<CurrencyReceiptDetailDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetReceiptByDocNo(
            int docno,
            [FromQuery] string brncode = "HO",
            CancellationToken cancellationToken = default)
        {
            var result = await _mediator.Send(new GetCurrencyReceiptByDocNoQuery(docno, brncode), cancellationToken);
            if (result == null)
                return NotFound(ApiResponse<object>.Failure($"Currency receipt voucher DocNo {docno} was not found."));

            return Ok(ApiResponse<CurrencyReceiptDetailDto>.Success(result, "Currency receipt details retrieved successfully."));
        }

        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<int>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateReceipt(
            [FromBody] CreateCurrencyReceiptCommand command,
            CancellationToken cancellationToken)
        {
            var docno = await _mediator.Send(command, cancellationToken);
            var response = ApiResponse<int>.Success(docno, "Currency receipt created and posted successfully.");
            return CreatedAtAction(nameof(GetReceiptByDocNo), new { docno, brncode = command.Brncode }, response);
        }

        [HttpPut("{docno:int}")]
        [ProducesResponseType(typeof(ApiResponse<int>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateReceipt(
            int docno,
            [FromBody] UpdateCurrencyReceiptCommand command,
            CancellationToken cancellationToken)
        {
            if (command.Docno != 0 && command.Docno != docno)
                return BadRequest(ApiResponse<object>.Failure("Route Docno does not match payload Docno."));

            var result = await _mediator.Send(command with { Docno = docno }, cancellationToken);
            return Ok(ApiResponse<int>.Success(result, "Currency receipt updated and reposted successfully."));
        }
    }
}
