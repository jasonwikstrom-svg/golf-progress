using GolfProgress.Api.Services.StrokesGained;

namespace GolfProgress.Tests;

public class HandicapAdjustmentTests
{
    [Fact]
    public void Handicap_zero_keeps_the_pro_value()
    {
        Assert.Equal(3.5m, HandicapAdjustment.Apply(3.5m, 0));
    }

    [Fact]
    public void One_stroke_stays_one_stroke_for_any_handicap()
    {
        Assert.Equal(1m, HandicapAdjustment.Apply(1m, 18));
    }

    [Fact]
    public void Only_the_part_above_one_stroke_is_scaled()
    {
        // 1 + (3 - 1) * (1 + 0.02 * 10) = 3.4
        Assert.Equal(3.4m, HandicapAdjustment.Apply(3m, 10));
    }
}