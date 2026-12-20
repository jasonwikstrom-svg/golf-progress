using GolfProgress.Api.Data;
using GolfProgress.Api.Dtos.Shots;
using GolfProgress.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace GolfProgress.Api.Services;

public interface IShotService
{
    Task<HoleShotsResponse?> GetAsync(int userId, int roundId, int holeNumber);
    Task<HoleShotsResponse?> SaveAsync(int userId, int roundId, int holeNumber, SaveShotsRequest request);
}

public class ShotService(AppDbContext db) : IShotService
{
    public async Task<HoleShotsResponse?> GetAsync(int userId, int roundId, int holeNumber)
    {
        var hole = await FindHoleAsync(userId, roundId, holeNumber);
        return hole is null ? null : ToResponse(hole);
    }
    
    public async Task<HoleShotsResponse?> SaveAsync(int userId, int roundId, int holeNumber, SaveShotsRequest request)
    {
        var hole = await FindHoleAsync(userId, roundId, holeNumber);
        if (hole is null) return null;

        // Replace all shots on the hole
        db.Shots.RemoveRange(hole.Shots);
        hole.Shots = request.Shots
            .Select((s, i) => new Shot
            {
                ShotNumber = i + 1,
                DistanceToHoleM = s.DistanceToHoleM,
                Lie = s.Lie,
                Penalty = s.Penalty,
                Category = ShotCategorizer.Categorize(i + 1, hole.Par, s.Lie, s.DistanceToHoleM)
            })
            .ToList();

        await db.SaveChangesAsync();
        return ToResponse(hole);
    }
    
    private Task<Hole?> FindHoleAsync(int userId, int roundId, int holeNumber) =>
        db.Holes
            .Include(h => h.Shots)
            .FirstOrDefaultAsync(h => h.RoundId == roundId
                                      && h.HoleNumber == holeNumber
                                      && h.Round.UserId == userId);

    private static HoleShotsResponse ToResponse(Hole hole)
    {
        var shots = hole.Shots
            .OrderBy(s => s.ShotNumber)
            .Select(s => new ShotResponse(s.ShotNumber, s.DistanceToHoleM, s.Lie, s.Category, s.Penalty))
            .ToList();

        // Score = shots played + penalty strokes
        var score = shots.Count + shots.Count(s => s.Penalty);
        return new HoleShotsResponse(hole.HoleNumber, hole.Par, score, shots);
    }
}