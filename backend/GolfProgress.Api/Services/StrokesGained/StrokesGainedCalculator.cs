using GolfProgress.Api.Models;

namespace GolfProgress.Api.Services.StrokesGained;

public record SgShot(Category Category, Lie Lie, decimal DistanceM, bool Penalty);

public record StrokesGainedResult(decimal Total, IReadOnlyDictionary<Category, decimal> ByCategory, int ShotCount);

public class StrokesGainedCalculator(IExpectedStrokesProvider expectedStrokes)
{
    public StrokesGainedResult Calculate(IEnumerable<IReadOnlyList<SgShot>> holes, decimal handicap)
    {
        var byCategory = Enum.GetValues<Category>().ToDictionary(c => c, _ => 0m);
        var shotCount = 0;

        foreach (var hole in holes)
        {
            for (var i = 0; i < hole.Count; i++)
            {
                var shot = hole[i];
                var next = i + 1 < hole.Count ? hole[i + 1] : null;

                var start = Expected(shot, handicap);
                var end = next is null ? 0 : Expected(next, handicap);
                var penaltyStrokes = next?.Penalty == true ? 1 : 0;

                byCategory[shot.Category] += start - end - 1 - penaltyStrokes;
                shotCount++;
            }
        }
        
        return new StrokesGainedResult(byCategory.Values.Sum(), byCategory, shotCount);
    }
    
    private decimal Expected(SgShot shot, decimal handicap) =>
        HandicapAdjustment.Apply(expectedStrokes.GetExpected(shot.Lie, shot.DistanceM), handicap);
}