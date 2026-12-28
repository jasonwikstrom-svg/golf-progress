using GolfProgress.Api.Models;

namespace GolfProgress.Api.Services.StrokesGained;

public class BenchmarkTable : IExpectedStrokesProvider
{
    private readonly Dictionary<Lie, (decimal Distance, decimal Expected)[]> _points;

    public BenchmarkTable(IEnumerable<BenchmarkValue> values)
    {
        _points = values
            .GroupBy(v => v.Lie)
            .ToDictionary(
                g => g.Key,
                g => g.OrderBy(v => v.DistanceM).Select(v => (v.DistanceM, v.ExpectedStrokes)).ToArray());
    }

    public decimal GetExpected(Lie lie, decimal distanceM)
    {
        if (!_points.TryGetValue(lie, out var points) || points.Length == 0)
            throw new InvalidOperationException($"No benchmark values for {lie}.");

        // Outside the table: use the nearest value
        if (distanceM <= points[0].Distance) return points[0].Expected;
        if (distanceM >= points[^1].Distance) return points[^1].Expected;

        // Between two rows: draw a straight line between them
        for (var i = 1; i < points.Length; i++)
        {
            if (distanceM > points[i].Distance) continue;

            var (d0, e0) = points[i - 1];
            var (d1, e1) = points[i];
            return e0 + (e1 - e0) * (distanceM - d0) / (d1 - d0);
        }

        return points[^1].Expected;
    }
}