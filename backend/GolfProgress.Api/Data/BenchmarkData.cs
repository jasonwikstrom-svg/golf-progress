using GolfProgress.Api.Models;

namespace GolfProgress.Api.Data;

// PGA Tour baseline: average strokes to hole out by lie and distance.
// Sources: Broadie (2012), "Assessing Golfer Performance on the PGA TOUR", Table B.1,
// and Broadie (2014), Every Shot Counts, as published in github.com/shottogolf/strokes-gained (MIT).
// Stored as handicap level 0 (pro). Other levels are calculated with HandicapAdjustment.
public static class BenchmarkData
{
    public const int ProLevel = 0;
    private const decimal MetersPerYard = 0.9144m;
    private const decimal MetersPerFoot = 0.3048m;

    private static readonly (int Yards, decimal Expected)[] Tee =
    [
        (100, 2.92m), (150, 2.98m), (175, 3.04m), (200, 3.12m), (300, 3.71m), (350, 3.89m),
        (400, 3.99m), (450, 4.13m), (500, 4.41m), (550, 4.70m), (600, 4.82m),
    ];

    private static readonly (int Yards, decimal Fairway, decimal Rough, decimal Sand, decimal Recovery)[] OffGreen =
    [
        (20, 2.40m, 2.59m, 2.53m, 3.51m),
        (30, 2.52m, 2.70m, 2.66m, 3.57m),
        (50, 2.66m, 2.87m, 2.92m, 3.79m),
        (75, 2.74m, 2.95m, 3.23m, 3.84m),
        (100, 2.80m, 3.02m, 3.23m, 3.80m),
        (125, 2.87m, 3.10m, 3.21m, 3.78m),
        (150, 2.95m, 3.19m, 3.25m, 3.80m),
        (175, 3.06m, 3.29m, 3.37m, 3.82m),
        (200, 3.19m, 3.42m, 3.55m, 3.87m),
        (225, 3.35m, 3.56m, 3.74m, 3.93m),
        (250, 3.52m, 3.69m, 3.88m, 4.00m),
        (300, 3.78m, 3.90m, 4.04m, 4.20m),
        (400, 4.11m, 4.30m, 4.69m, 4.75m),
        (500, 4.50m, 4.77m, 5.40m, 5.22m),
        (600, 4.89m, 5.25m, 6.10m, 5.70m),
    ];

    // 1 ft = 1.00 is our own assumption: a tap-in always takes one stroke.
    private static readonly (int Feet, decimal Expected)[] Green =
    [
        (1, 1.00m), (3, 1.04m), (5, 1.23m), (8, 1.50m), (10, 1.61m), (15, 1.78m),
        (20, 1.87m), (30, 1.98m), (40, 2.06m), (60, 2.20m), (100, 2.45m),
    ];

    public static List<BenchmarkValue> All()
    {
        var values = new List<BenchmarkValue>();

        void Add(Lie lie, decimal meters, decimal expected) => values.Add(new BenchmarkValue
        {
            Id = values.Count + 1,
            HandicapLevel = ProLevel,
            Lie = lie,
            DistanceM = Math.Round(meters, 1),
            ExpectedStrokes = expected,
        });

        foreach (var (yards, expected) in Tee)
            Add(Lie.Tee, yards * MetersPerYard, expected);

        foreach (var (yards, fairway, rough, sand, recovery) in OffGreen)
        {
            var meters = yards * MetersPerYard;
            Add(Lie.Fairway, meters, fairway);
            Add(Lie.Rough, meters, rough);
            Add(Lie.Sand, meters, sand);
            Add(Lie.Recovery, meters, recovery);
        }

        foreach (var (feet, expected) in Green)
            Add(Lie.Green, feet * MetersPerFoot, expected);

        return values;
    }
}