using GenbaseGoldReports.Application.Common.Models;
using GenbaseGoldReports.Application.Features.Accounting.Commands.CreateJournal;
using GenbaseGoldReports.Application.Features.Accounting.Commands.UpdateJournal;
using GenbaseGoldReports.Application.Features.Accounting.Dtos;
using GenbaseGoldReports.Application.Features.Accounting.Queries.GetJournalByDocNo;
using GenbaseGoldReports.Application.Features.Accounting.Queries.GetJournals;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GenbaseGoldReports.Api.Controllers
{
    [Authorize]
    [Route("api/accounting/journals")]
    public class JournalsController : BaseApiController
    {
        private readonly ISender _mediator;

        public JournalsController(ISender mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<JournalsLedgerResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetJournals(
            [FromQuery] GetJournalsQuery query,
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(query, cancellationToken);
            return Ok(ApiResponse<JournalsLedgerResponse>.Success(result, "Journal vouchers retrieved successfully."));
        }

        [HttpGet("{docno:int}")]
        [ProducesResponseType(typeof(ApiResponse<JournalDetailDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetJournalByDocNo(
            int docno,
            [FromQuery] string brncode = "HO",
            CancellationToken cancellationToken = default)
        {
            var result = await _mediator.Send(new GetJournalByDocNoQuery(docno, brncode), cancellationToken);
            if (result == null)
                return NotFound(ApiResponse<object>.Failure($"Journal voucher DocNo {docno} was not found."));

            return Ok(ApiResponse<JournalDetailDto>.Success(result, "Journal voucher details retrieved successfully."));
        }

        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<int>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateJournal(
            [FromBody] CreateJournalCommand command,
            CancellationToken cancellationToken)
        {
            var docno = await _mediator.Send(command, cancellationToken);
            var response = ApiResponse<int>.Success(docno, "Journal voucher created and posted successfully.");
            return CreatedAtAction(nameof(GetJournalByDocNo), new { docno, brncode = command.Brncode }, response);
        }

        [HttpPut("{docno:int}")]
        [ProducesResponseType(typeof(ApiResponse<int>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateJournal(
            int docno,
            [FromBody] UpdateJournalCommand command,
            CancellationToken cancellationToken)
        {
            if (command.Docno != 0 && command.Docno != docno)
                return BadRequest(ApiResponse<object>.Failure("Route Docno does not match payload Docno."));

            var result = await _mediator.Send(command with { Docno = docno }, cancellationToken);
            return Ok(ApiResponse<int>.Success(result, "Journal voucher updated and reposted successfully."));
        }
    }
}
