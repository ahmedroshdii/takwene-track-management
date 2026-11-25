using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TrackManagement.Api.Common;
using TrackManagement.Application.Tracks;
using TrackManagement.Domain.Enums;

namespace TrackManagement.Api.Controllers;

[Route("api/tracks")]
public sealed class TracksController(ITrackService tracks) : ApiControllerBase
{
    /// <summary>Lists tracks, optionally filtered by artist, genre (case-insensitive) and status.</summary>
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<TrackResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetAll(
        [FromQuery] int? artistId,
        [FromQuery] string? genre,
        [FromQuery] TrackStatus? status,
        CancellationToken cancellationToken) =>
        Ok(await tracks.GetAllAsync(new TrackFilter(artistId, genre, status), cancellationToken));

    /// <summary>Gets a track with its DSP distribution statuses.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType<TrackDetailsResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        var result = await tracks.GetByIdAsync(id, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : Problem(result.Error);
    }

    /// <summary>Creates a draft track for an artist. Requires a JWT.</summary>
    [HttpPost]
    [Authorize]
    [ProducesResponseType<TrackDetailsResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create(CreateTrackRequest request, CancellationToken cancellationToken)
    {
        var result = await tracks.CreateAsync(request, cancellationToken);

        return result.IsSuccess
            ? CreatedAtAction(nameof(GetById), new { id = result.Value.Id }, result.Value)
            : Problem(result.Error);
    }

    /// <summary>Submits a track to one or more DSPs. Requires a JWT.</summary>
    [HttpPost("{id:int}/distribute")]
    [Authorize]
    [ProducesResponseType<TrackDetailsResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Distribute(int id, DistributeTrackRequest request, CancellationToken cancellationToken)
    {
        var result = await tracks.DistributeAsync(id, request, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : Problem(result.Error);
    }

    /// <summary>Updates a track's status (draft → submitted → distributed). Requires a JWT.</summary>
    [HttpPatch("{id:int}/status")]
    [Authorize]
    [ProducesResponseType<TrackDetailsResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> UpdateStatus(int id, UpdateTrackStatusRequest request, CancellationToken cancellationToken)
    {
        var result = await tracks.UpdateStatusAsync(id, request, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : Problem(result.Error);
    }
}
