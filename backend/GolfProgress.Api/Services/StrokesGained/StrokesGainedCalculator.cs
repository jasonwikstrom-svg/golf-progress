using GolfProgress.Api.Models;

namespace GolfProgress.Api.Services.StrokesGained;

public record SgShot(Category Category, Lie Lie, decimal DistanceM, bool Penalty, int HoleNumber = 0, int ShotNumber = 0);

public record ShotStrokesGained(SgShot Shot, decimal StrokesGained);

public record StrokesGainedResult(
    decimal Total,
    IReadOnlyDictionary<Category, decimal> ByCategory,
    int ShotCount,
    IReadOnlyList<ShotStrokesGained> Shots);

public class StrokesGainedCalculator(IExpectedStrokesProvider expectedStrokes)
{
    public StrokesGainedResult Calculate(IEnumerable<IReadOnlyList<SgShot>> holes, decimal handicap)
    {
        var byCategory = Enum.GetValues<Category>().ToDictionary(c => c, _ => 0m);
        var shots = new List<ShotStrokesGained>();
        var shotCount = 0;

        foreach (var hole in holes)
        {
            for (var i = 0; i < hole.Count; i++)
            {
                var shot = hole[i];
                var next = i + 1 < hole.Count ? hole[i + 1] : null;

                var start = Expected(shot, handicap);
                var end = next is null ? 0 : Expected(next, handicap); // holed after the last shot
                var penaltyStrokes = next?.Penalty == true ? 1 : 0;

                var strokesGained = start - end - 1 - penaltyStrokes;
                byCategory[shot.Category] += strokesGained;
                shots.Add(new ShotStrokesGained(shot, strokesGained));
                shotCount++;
            }
        }

        return new StrokesGainedResult(byCategory.Values.Sum(), byCategory, shotCount, shots);
    }

    private decimal Expected(SgShot shot, decimal handicap) =>
        HandicapAdjustment.Apply(expectedStrokes.GetExpected(shot.Lie, shot.DistanceM), handicap);
}