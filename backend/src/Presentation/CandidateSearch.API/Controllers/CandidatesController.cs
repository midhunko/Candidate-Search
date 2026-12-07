using Application.Candidates.Queries.SearchCandidates;
using Application.Common.Models;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CandidateSearch.API.Controllers;

[ApiController]
[Authorize]
[Route("api/candidates")]
public sealed class CandidatesController : ControllerBase
{
    private readonly ISender _sender;

    public CandidatesController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet("search")]
    [ProducesResponseType(typeof(PaginatedResult<CandidateDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<PaginatedResult<CandidateDto>>> Search(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] int? minAge = null,
        [FromQuery] int? maxAge = null,
        [FromQuery] string? gender = null,
        [FromQuery] string? location = null,
        [FromQuery] string? education = null,
        [FromQuery] DateOnly? createdFrom = null,
        [FromQuery] DateOnly? createdTo = null,
        [FromQuery] DateOnly? lastLoginFrom = null,
        [FromQuery] DateOnly? lastLoginTo = null,
        [FromQuery] string? sortBy = null,
        [FromQuery] string? sortOrder = null,
        CancellationToken cancellationToken = default)
    {
        // Support both comma-separated (?education=BTech,MTech) and repeated (?education=BTech&education=MTech) params.
        var rawEducation = string.IsNullOrWhiteSpace(education)
            ? Request.Query["education"].ToString()
            : Request.Query["education"].ToString();

        var query = new SearchCandidatesQuery(
            Page: page,
            PageSize: pageSize,
            MinAge: minAge,
            MaxAge: maxAge,
            Gender: gender,
            Location: location,
            Education: string.IsNullOrWhiteSpace(rawEducation) ? education : rawEducation,
            CreatedFrom: createdFrom,
            CreatedTo: createdTo,
            LastLoginFrom: lastLoginFrom,
            LastLoginTo: lastLoginTo,
            SortBy: sortBy,
            SortOrder: sortOrder);

        var result = await _sender.Send(query, cancellationToken);
        return Ok(result);
    }
}
