using GolfProgress.Api.Dtos.Analysis;
using GolfProgress.Api.Extensions;
using GolfProgress.Api.Services.StrokesGained;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GolfProgress.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/rounds/{roundId:int}/analysis")]
public class AnalysisController(IStrokesGainedService strokesGainedService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<RoundAnalysisResponse>> Get(int roundId)
    {
        var result = await strokesGainedService.GetRoundAnalysisAsync(User.GetUserId(), roundId);
        return result is null ? NotFound() : Ok(result);
    }
}