using GolfProgress.Api.Data;
using GolfProgress.Api.Models;
using GolfProgress.Api.Services.StrokesGained;

namespace GolfProgress.Tests;

public class BenchmarkTableTests
{
    private static readonly BenchmarkTable SimpleTable = new(
    [
        new BenchmarkValue { Lie = Lie.Fairway, DistanceM = 100, ExpectedStrokes = 3.0m },
        new BenchmarkValue { Lie = Lie.Fairway, DistanceM = 200, ExpectedStrokes = 4.0m },
    ]);

    [Fact]
    public void Returns_exact_value_on_a_row()
    {
        Assert.Equal(3.0m, SimpleTable.GetExpected(Lie.Fairway, 100));
    }

    [Fact]
    public void Interpolates_between_rows()
    {
        Assert.Equal(3.5m, SimpleTable.GetExpected(Lie.Fairway, 150));
    }

    [Theory]
    [InlineData(50, 3.0)]
    [InlineData(300, 4.0)]
    public void Uses_nearest_value_outside_the_table(decimal distance, decimal expected)
    {
        Assert.Equal(expected, SimpleTable.GetExpected(Lie.Fairway, distance));
    }

    [Fact]
    public void Throws_for_lie_without_values()
    {
        Assert.Throws<InvalidOperationException>(() => SimpleTable.GetExpected(Lie.Sand, 10));
    }

    [Fact]
    public void Real_data_matches_the_source()
    {
        var table = new BenchmarkTable(BenchmarkData.All());

        Assert.Equal(2.80m, table.GetExpected(Lie.Fairway, 91.4m)); // 100 yards
        Assert.Equal(1.50m, table.GetExpected(Lie.Green, 2.4m));    // 8 feet
    }

    [Fact]
    public void Seed_data_has_unique_ids_and_rows()
    {
        var values = BenchmarkData.All();

        Assert.Equal(values.Count, values.Select(v => v.Id).Distinct().Count());
        Assert.Equal(values.Count, values.Select(v => (v.Lie, v.DistanceM)).Distinct().Count());
    }
}