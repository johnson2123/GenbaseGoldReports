using GenbaseGoldReports.Application.Common.Models;
using GenbaseGoldReports.Application.Features.Sales.Commands.CreateMetalSalesFixing;
using GenbaseGoldReports.Application.Features.Sales.Commands.UpdateMetalSalesFixing;
using GenbaseGoldReports.Application.Features.Sales.Queries.GetMetalSalesFixingById;
using GenbaseGoldReports.Application.Features.Sales.Queries.GetMetalSalesFixingLedger;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GenbaseGoldReports.Api.Controllers
{
    [Authorize]
    [Route("api/sales/metal-fixing")]
    public class MetalSalesFixingController : BaseApiController
    {
        private readonly ISender _mediator;

        public MetalSalesFixingController(ISender mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<CreateMetalSalesFixingResult>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateMetalSalesFixing(
            [FromBody] CreateMetalSalesFixingCommand command,
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(command, cancellationToken);
            var response = ApiResponse<CreateMetalSalesFixingResult>.Success(result, "Metal sales fixing posted successfully.");
            return StatusCode(StatusCodes.Status201Created, response);
        }

        [HttpPut("{docno:int}")]
        [ProducesResponseType(typeof(ApiResponse<UpdateMetalSalesFixingResult>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateMetalSalesFixing(
            int docno,
            [FromBody] UpdateMetalSalesFixingCommand command,
            CancellationToken cancellationToken)
        {
            if (command.Docno != 0 && command.Docno != docno)
                return BadRequest(ApiResponse<object>.Failure("Route Docno does not match payload Docno."));

            var result = await _mediator.Send(command with { Docno = docno }, cancellationToken);
            return Ok(ApiResponse<UpdateMetalSalesFixingResult>.Success(result, "Metal sales fixing updated successfully."));
        }

        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<MetalSalesFixingLedgerResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetMetalSalesFixingLedger(
            [FromQuery] GetMetalSalesFixingLedgerQuery query,
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(query, cancellationToken);
            return Ok(ApiResponse<MetalSalesFixingLedgerResponse>.Success(result, "Metal sales fixing ledger retrieved successfully."));
        }

        [HttpGet("{docno:int}")]
        [ProducesResponseType(typeof(ApiResponse<MetalSalesFixingDetailsDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetMetalSalesFixingById(
            int docno,
            [FromQuery] string? doctype = "MSF",
            CancellationToken cancellationToken = default)
        {
            var result = await _mediator.Send(new GetMetalSalesFixingByIdQuery(docno, doctype), cancellationToken);
            if (result == null)
                return NotFound(ApiResponse<object>.Failure($"Metal sales fixing voucher with DocNo {docno} was not found."));

            return Ok(ApiResponse<MetalSalesFixingDetailsDto>.Success(result, "Metal sales fixing details retrieved successfully."));
        }
    }
}
