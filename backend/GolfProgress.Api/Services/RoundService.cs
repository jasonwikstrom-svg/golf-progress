using GolfProgress.Api.Data;
using GolfProgress.Api.Dtos.Rounds;
using GolfProgress.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace GolfProgress.Api.Services;

public interface IRoundService
{
    Task<RoundResponse?> CreateAsync(int userId, CreateRoundRequest request);
    Task<List<RoundSummaryResponse>> GetAllAsync(int userId);
    Task<RoundResponse?> GetByIdAsync(int userId, int roundId);
}

public class RoundService(AppDbContext db) : IRoundService
{
    public async Task<RoundResponse?> CreateAsync(int userId, CreateRoundRequest request)
    {
        var user = await db.Users.FindAsync(userId);
        if (user is null)
            return null;

        var round = new Round
        {
            UserId = userId,
            CourseName = request.CourseName.Trim(),
            Date = request.Date,
            HandicapAtTime = user.Handicap,
            Holes = request.Pars
                .Select((par, index) => new Hole { HoleNumber = index + 1, Par = par })
                .ToList()
        };

        db.Rounds.Add(round);
        await db.SaveChangesAsync();

        return ToResponse(round);
    }

    public async Task<List<RoundSummaryResponse>> GetAllAsync(int userId)
    {
        return await db.Rounds
            .Where(r => r.UserId == userId)
            .OrderByDescending(r => r.Date)
            .Select(r => new RoundSummaryResponse(
                r.Id,
                r.CourseName,
                r.Date,
                r.Holes.Count,
                r.Holes.Sum(h => h.Par)))
            .ToListAsync();
    }

    // Returns null if the round does not exist or does not belong to the user.
    public async Task<RoundResponse?> GetByIdAsync(int userId, int roundId)
    {
        var round = await db.Rounds
            .Include(r => r.Holes)
            .ThenInclude(h => h.Shots)
            .SingleOrDefaultAsync(r => r.Id == roundId && r.UserId == userId);

        return round is null ? null : ToResponse(round);
    }

    private static RoundResponse ToResponse(Round round)
    {
        var holes = round.Holes
            .OrderBy(h => h.HoleNumber)
            .Select(h => new HoleResponse(
                h.Id,
                h.HoleNumber,
                h.Par,
                h.Shots.Count == 0 ? null : h.Shots.Count + h.Shots.Count(s => s.Penalty)))
            .ToList();

        return new RoundResponse(
            round.Id,
            round.CourseName,
            round.Date,
            round.HandicapAtTime,
            holes.Sum(h => h.Par),
            holes);
    }
}