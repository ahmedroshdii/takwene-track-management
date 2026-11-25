using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TrackManagement.Api.Common;
using TrackManagement.Application.Artists;

namespace TrackManagement.Api.Controllers;

[Route("api/artists")]
public sealed class ArtistsController(IArtistService artists) : ApiControllerBase
{
    /// <summary>Lists all artists, ordered by name.</summary>
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<ArtistResponse>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken) =>
        Ok(await artists.GetAllAsync(cancellationToken));

    /// <summary>Creates an artist. Requires a JWT.</summary>
    [HttpPost]
    [Authorize]
    [ProducesResponseType<ArtistResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create(CreateArtistRequest request, CancellationToken cancellationToken)
    {
        var result = await artists.CreateAsync(request, cancellationToken);

        return result.IsSuccess
            ? StatusCode(StatusCodes.Status201Created, result.Value)
            : Problem(result.Error);
    }
}
