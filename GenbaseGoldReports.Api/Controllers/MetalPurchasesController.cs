using GenbaseGoldReports.Application.Common.Models;
using GenbaseGoldReports.Application.Features.Purchases.Commands.CreateMetalPurchase;
using GenbaseGoldReports.Application.Features.Purchases.Commands.UpdateMetalPurchase;
using GenbaseGoldReports.Application.Features.Purchases.Queries.GetMetalPurchaseById;
using GenbaseGoldReports.Application.Features.Purchases.Queries.GetMetalPurchaseLedger;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GenbaseGoldReports.Api.Controllers
{
    [Authorize]
    [Route("api/purchases/metal")]
    public class MetalPurchasesController : BaseApiController
    {
        private readonly ISender _mediator;

        public MetalPurchasesController(ISender mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<MetalPurchaseLedgerResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetPurchaseLedger(
            [FromQuery] GetMetalPurchaseLedgerQuery query,
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(query, cancellationToken);
            return Ok(ApiResponse<MetalPurchaseLedgerResponse>.Success(result, "Purchase ledger retrieved successfully."));
        }

        [HttpGet("{docno:int}")]
        [ProducesResponseType(typeof(ApiResponse<MetalPurchaseDetailsDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetPurchaseById(
            int docno,
            [FromQuery] string? doctype = "MPU",
            CancellationToken cancellationToken = default)
        {
            var result = await _mediator.Send(new GetMetalPurchaseByIdQuery(docno, doctype), cancellationToken);
            if (result == null)
                return NotFound(ApiResponse<object>.Failure($"Voucher with DocNo {docno} was not found."));

            return Ok(ApiResponse<MetalPurchaseDetailsDto>.Success(result, "Voucher details retrieved successfully."));
        }

        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<CreateMetalPurchaseResult>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreatePurchase(
            [FromBody] CreateMetalPurchaseCommand command,
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(command, cancellationToken);
            var response = ApiResponse<CreateMetalPurchaseResult>.Success(result, "Metal purchase posted successfully.");
            return CreatedAtAction(nameof(GetPurchaseById), new { docno = result.Docno }, response);
        }

        [HttpPut("{docno:int}")]
        [ProducesResponseType(typeof(ApiResponse<UpdateMetalPurchaseResult>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdatePurchase(
            int docno,
            [FromBody] UpdateMetalPurchaseCommand command,
            CancellationToken cancellationToken)
        {
            if (command.Docno != 0 && command.Docno != docno)
                return BadRequest(ApiResponse<object>.Failure("Route Docno does not match payload Docno."));

            var result = await _mediator.Send(command with { Docno = docno }, cancellationToken);
            return Ok(ApiResponse<UpdateMetalPurchaseResult>.Success(result, "Metal purchase updated successfully."));
        }
    }
}
