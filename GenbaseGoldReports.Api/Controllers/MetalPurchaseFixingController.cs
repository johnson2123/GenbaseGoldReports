using GenbaseGoldReports.Application.Common.Models;
using GenbaseGoldReports.Application.Features.Purchases.Commands.CreateMetalPurchaseFixing;
using GenbaseGoldReports.Application.Features.Purchases.Commands.UpdateMetalPurchaseFixing;
using GenbaseGoldReports.Application.Features.Purchases.Queries.GetMetalPurchaseFixingById;
using GenbaseGoldReports.Application.Features.Purchases.Queries.GetMetalPurchaseFixingLedger;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GenbaseGoldReports.Api.Controllers
{
    [Authorize]
    [Route("api/purchases/metal-fixing")]
    public class MetalPurchaseFixingController : BaseApiController
    {
        private readonly ISender _mediator;

        public MetalPurchaseFixingController(ISender mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<CreateMetalPurchaseFixingResult>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateMetalPurchaseFixing(
            [FromBody] CreateMetalPurchaseFixingCommand command,
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(command, cancellationToken);
            var response = ApiResponse<CreateMetalPurchaseFixingResult>.Success(result, "Metal purchase fixing posted successfully.");
            return StatusCode(StatusCodes.Status201Created, response);
        }

        [HttpPut("{docno:int}")]
        [ProducesResponseType(typeof(ApiResponse<UpdateMetalPurchaseFixingResult>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateMetalPurchaseFixing(
            int docno,
            [FromBody] UpdateMetalPurchaseFixingCommand command,
            CancellationToken cancellationToken)
        {
            if (command.Docno != 0 && command.Docno != docno)
                return BadRequest(ApiResponse<object>.Failure("Route Docno does not match payload Docno."));

            var result = await _mediator.Send(command with { Docno = docno }, cancellationToken);
            return Ok(ApiResponse<UpdateMetalPurchaseFixingResult>.Success(result, "Metal purchase fixing updated successfully."));
        }

        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<MetalPurchaseFixingLedgerResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetMetalPurchaseFixingLedger(
            [FromQuery] GetMetalPurchaseFixingLedgerQuery query,
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(query, cancellationToken);
            return Ok(ApiResponse<MetalPurchaseFixingLedgerResponse>.Success(result, "Metal purchase fixing ledger retrieved successfully."));
        }

        [HttpGet("{docno:int}")]
        [ProducesResponseType(typeof(ApiResponse<MetalPurchaseFixingDetailsDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetMetalPurchaseFixingById(
            int docno,
            [FromQuery] string? doctype = "MPF",
            CancellationToken cancellationToken = default)
        {
            var result = await _mediator.Send(new GetMetalPurchaseFixingByIdQuery(docno, doctype), cancellationToken);
            if (result == null)
                return NotFound(ApiResponse<object>.Failure($"Metal purchase fixing voucher with DocNo {docno} was not found."));

            return Ok(ApiResponse<MetalPurchaseFixingDetailsDto>.Success(result, "Metal purchase fixing details retrieved successfully."));
        }
    }
}
