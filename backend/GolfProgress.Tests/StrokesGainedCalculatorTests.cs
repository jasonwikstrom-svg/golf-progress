using GolfProgress.Api.Models;
using GolfProgress.Api.Services.StrokesGained;

namespace GolfProgress.Tests;

public class StrokesGainedCalculatorTests
{
    // Simple fake baseline so results are easy to check by hand
    private class FakeExpected : IExpectedStrokesProvider
    {
        public decimal GetExpected(Lie lie, decimal distanceM) =>
            lie == Lie.Green ? 1m + distanceM * 0.1m : 2m + distanceM * 0.01m;
    }

    private readonly StrokesGainedCalculator _calculator = new(new FakeExpected());

    [Fact]
    public void Calculates_strokes_gained_per_category()
    {
        // Expected: tee 5, fairway 3, green 5 m 1.5, green 0.5 m 1.05. Score 4.
        var hole = new List<SgShot>
        {
            new(Category.Tee, Lie.Tee, 300, false),
            new(Category.Approach, Lie.Fairway, 100, false),
            new(Category.Putting, Lie.Green, 5, false),
            new(Category.Putting, Lie.Green, 0.5m, false),
        };

        var result = _calculator.Calculate([hole], handicap: 0);

        Assert.Equal(1.0m, result.ByCategory[Category.Tee]);       // 5 - 3 - 1
        Assert.Equal(0.5m, result.ByCategory[Category.Approach]);  // 3 - 1.5 - 1
        Assert.Equal(-0.5m, result.ByCategory[Category.Putting]);  // -0.55 + 0.05
        Assert.Equal(0m, result.ByCategory[Category.ShortGame]);
        Assert.Equal(1.0m, result.Total);
        Assert.Equal(4, result.ShotCount);
    }

    [Fact]
    public void Total_equals_expected_from_tee_minus_score()
    {
        var hole = new List<SgShot>
        {
            new(Category.Tee, Lie.Tee, 350, false),
            new(Category.Approach, Lie.Rough, 120, false),
            new(Category.ShortGame, Lie.Sand, 15, false),
            new(Category.Putting, Lie.Green, 4, false),
            new(Category.Putting, Lie.Green, 1, false),
        };
        const decimal handicap = 18;

        var result = _calculator.Calculate([hole], handicap);

        var expectedFromTee = HandicapAdjustment.Apply(new FakeExpected().GetExpected(Lie.Tee, 350), handicap);
        Assert.Equal(expectedFromTee - 5, result.Total);
    }

    [Fact]
    public void Penalty_is_charged_to_the_shot_before_the_drop()
    {
        // Tee shot into water, drop in rough with penalty, then one putt. Score 3 + 1 = 4.
        var hole = new List<SgShot>
        {
            new(Category.Tee, Lie.Tee, 300, false),        // 5
            new(Category.Approach, Lie.Rough, 150, true),  // 3.5
            new(Category.Putting, Lie.Green, 3, false),    // 1.3
        };

        var result = _calculator.Calculate([hole], handicap: 0);

        Assert.Equal(-0.5m, result.ByCategory[Category.Tee]);     // 5 - 3.5 - 1 - 1
        Assert.Equal(1.2m, result.ByCategory[Category.Approach]); // 3.5 - 1.3 - 1
        Assert.Equal(1.0m, result.Total);                         // 5 - 4
    }

    [Fact]
    public void Holes_without_shots_are_ignored()
    {
        var result = _calculator.Calculate([new List<SgShot>()], handicap: 10);

        Assert.Equal(0m, result.Total);
        Assert.Equal(0, result.ShotCount);
    }
}