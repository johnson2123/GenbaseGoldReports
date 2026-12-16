using GenbaseGoldReports.Application.Common.Models;
using GenbaseGoldReports.Application.Features.Accounting.Commands.CreateCurrencyPayment;
using GenbaseGoldReports.Application.Features.Accounting.Commands.UpdateCurrencyPayment;
using GenbaseGoldReports.Application.Features.Accounting.Dtos;
using GenbaseGoldReports.Application.Features.Accounting.Queries.GetCurrencyPaymentByDocNo;
using GenbaseGoldReports.Application.Features.Accounting.Queries.GetCurrencyPayments;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GenbaseGoldReports.Api.Controllers
{
    [Authorize]
    [Route("api/accounting/currency-payments")]
    public class CurrencyPaymentsController : BaseApiController
    {
        private readonly ISender _mediator;

        public CurrencyPaymentsController(ISender mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<CurrencyPaymentsLedgerResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetPayments(
            [FromQuery] GetCurrencyPaymentsQuery query,
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(query, cancellationToken);
            return Ok(ApiResponse<CurrencyPaymentsLedgerResponse>.Success(result, "Currency payments retrieved successfully."));
        }

        [HttpGet("{docno:int}")]
        [ProducesResponseType(typeof(ApiResponse<CurrencyPaymentDetailDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetPaymentByDocNo(
            int docno,
            [FromQuery] string brncode = "HO",
            CancellationToken cancellationToken = default)
        {
            var result = await _mediator.Send(new GetCurrencyPaymentByDocNoQuery(docno, brncode), cancellationToken);
            if (result == null)
                return NotFound(ApiResponse<object>.Failure($"Currency payment voucher DocNo {docno} was not found."));

            return Ok(ApiResponse<CurrencyPaymentDetailDto>.Success(result, "Currency payment details retrieved successfully."));
        }

        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<int>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreatePayment(
            [FromBody] CreateCurrencyPaymentCommand command,
            CancellationToken cancellationToken)
        {
            var docno = await _mediator.Send(command, cancellationToken);
            var response = ApiResponse<int>.Success(docno, "Currency payment created and posted successfully.");
            return CreatedAtAction(nameof(GetPaymentByDocNo), new { docno, brncode = command.Brncode }, response);
        }

        [HttpPut("{docno:int}")]
        [ProducesResponseType(typeof(ApiResponse<int>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdatePayment(
            int docno,
            [FromBody] UpdateCurrencyPaymentCommand command,
            CancellationToken cancellationToken)
        {
            if (command.Docno != 0 && command.Docno != docno)
                return BadRequest(ApiResponse<object>.Failure("Route Docno does not match payload Docno."));

            var result = await _mediator.Send(command with { Docno = docno }, cancellationToken);
            return Ok(ApiResponse<int>.Success(result, "Currency payment updated and reposted successfully."));
        }
    }
}
