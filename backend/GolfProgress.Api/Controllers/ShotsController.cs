using GolfProgress.Api.Dtos.Shots;
using GolfProgress.Api.Extensions;
using GolfProgress.Api.Models;
using GolfProgress.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GolfProgress.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/rounds/{roundId:int}/holes/{holeNumber:int}/shots")]
public class ShotsController(IShotService shotService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<HoleShotsResponse>> Get(int roundId, int holeNumber)
    {
        var result = await shotService.GetAsync(User.GetUserId(), roundId, holeNumber);
        return result is null ? NotFound() : Ok(result);
    }
    
    [HttpPut]
    public async Task<ActionResult<HoleShotsResponse>> Save(int roundId, int holeNumber, SaveShotsRequest request)
    {
        var error = Validate(request);
        if (error is not null) return BadRequest(new { message = error });

        var result = await shotService.SaveAsync(User.GetUserId(), roundId, holeNumber, request);
        return result is null ? NotFound() : Ok(result);
    }
    
    private static string? Validate(SaveShotsRequest request)
    {
        if (request.Shots is null || request.Shots.Count == 0) return "A hole needs at least one shot.";
        if (request.Shots.Count > 15) return "A hole can have at most 15 shots.";
        if (request.Shots[0].Lie != Lie.Tee) return "The first shot must be from the tee.";
        if (request.Shots.Skip(1).Any(s => s.Lie == Lie.Tee)) return "Only the first shot can be from the tee.";
        if (request.Shots.Any(s => s.DistanceToHoleM <= 0 || s.DistanceToHoleM > 700))
            return "Distance must be between 0 and 700 m.";
        return null;
    }
}