using GolfProgress.Api.Dtos.Rounds;
using GolfProgress.Api.Extensions;
using GolfProgress.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GolfProgress.Api.Controllers;

[ApiController]
[Route("api/rounds")]
[Authorize]
public class RoundsController(IRoundService roundService) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<RoundResponse>> Create(CreateRoundRequest request)
    {
        if (request.Pars.Length is not (9 or 18))
            return BadRequest(new { message = "A round must have 9 or 18 holes." });

        if (request.Pars.Any(par => par is < 3 or > 5))
            return BadRequest(new { message = "Par must be between 3 and 5." });

        var round = await roundService.CreateAsync(User.GetUserId(), request);
        if (round is null)
            return Unauthorized();

        return CreatedAtAction(nameof(GetById), new { id = round.Id }, round);
    }

    [HttpGet]
    public async Task<ActionResult<List<RoundSummaryResponse>>> GetAll()
    {
        return Ok(await roundService.GetAllAsync(User.GetUserId()));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<RoundResponse>> GetById(int id)
    {
        var round = await roundService.GetByIdAsync(User.GetUserId(), id);
        return round is null ? NotFound() : Ok(round);
    }
}