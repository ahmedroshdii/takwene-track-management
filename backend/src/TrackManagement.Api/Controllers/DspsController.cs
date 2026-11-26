using Microsoft.AspNetCore.Mvc;
using TrackManagement.Api.Common;
using TrackManagement.Application.Dsps;

namespace TrackManagement.Api.Controllers;

[Route("api/dsps")]
public sealed class DspsController(IDspService dsps) : ApiControllerBase
{
    /// <summary>Lists the DSPs a track can be distributed to.</summary>
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<DspResponse>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken) =>
        Ok(await dsps.GetAllAsync(cancellationToken));
}
