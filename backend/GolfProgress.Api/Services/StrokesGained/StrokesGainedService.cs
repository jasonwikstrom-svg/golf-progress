using GolfProgress.Api.Data;
using GolfProgress.Api.Dtos.Analysis;
using GolfProgress.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace GolfProgress.Api.Services.StrokesGained;

public interface IStrokesGainedService
{
    Task<RoundAnalysisResponse?> GetRoundAnalysisAsync(int userId, int roundId);
}

public class StrokesGainedService(AppDbContext db) : IStrokesGainedService
{
    // Returns null if the round does not exist or does not belong to the user.
    public async Task<RoundAnalysisResponse?> GetRoundAnalysisAsync(int userId, int roundId)
    {
        var round = await db.Rounds
            .Include(r => r.Holes)
                .ThenInclude(h => h.Shots)
            .AsNoTracking()
            .SingleOrDefaultAsync(r => r.Id == roundId && r.UserId == userId);

        if (round is null) return null;

        var benchmarks = await db.BenchmarkValues
            .Where(b => b.HandicapLevel == BenchmarkData.ProLevel)
            .AsNoTracking()
            .ToListAsync();

        var loggedHoles = round.Holes
            .Where(h => h.Shots.Count > 0)
            .OrderBy(h => h.HoleNumber)
            .Select(h => h.Shots
                .OrderBy(s => s.ShotNumber)
                .Select(s => new SgShot(s.Category, s.Lie, s.DistanceToHoleM, s.Penalty))
                .ToList())
            .ToList();

        var calculator = new StrokesGainedCalculator(new BenchmarkTable(benchmarks));
        var result = calculator.Calculate(loggedHoles, round.HandicapAtTime);

        var shotsPerCategory = loggedHoles
            .SelectMany(h => h)
            .GroupBy(s => s.Category)
            .ToDictionary(g => g.Key, g => g.Count());

        var categories = result.ByCategory
            .Select(c => new CategoryResult(
                c.Key,
                Math.Round(c.Value, 2),
                shotsPerCategory.GetValueOrDefault(c.Key)))
            .ToList();

        // Weakest = lowest strokes gained among categories the player actually used
        var weakest = categories
            .Where(c => c.Shots > 0)
            .OrderBy(c => c.StrokesGained)
            .Select(c => (Category?)c.Category)
            .FirstOrDefault();

        return new RoundAnalysisResponse(
            round.Id,
            round.CourseName,
            round.Date,
            round.HandicapAtTime,
            loggedHoles.Count,
            round.Holes.Count,
            Math.Round(result.Total, 2),
            categories,
            weakest);
    }
}