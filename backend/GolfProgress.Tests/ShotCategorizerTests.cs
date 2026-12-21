using GolfProgress.Api.Services;
using GolfProgress.Api.Models;

namespace GolfProgress.Tests;

public class ShotCategorizerTests
{
    [Theory]
    [InlineData(1, 4)]
    [InlineData(1, 5)]
    public void First_shot_on_par_4_or_5_is_tee(int shotNumber, int par)
    {
        var result = ShotCategorizer.Categorize(shotNumber, par, Lie.Tee, 350);
        Assert.Equal(Category.Tee, result);
    }
    
    [Fact]
    public void First_shot_on_par_3_is_approach()
    {
        var result = ShotCategorizer.Categorize(1, 3, Lie.Tee, 150);
        Assert.Equal(Category.Approach, result);
    }

    [Theory]
    [InlineData(2, 0.5)]
    [InlineData(3, 12)]
    [InlineData(4, 40)]
    public void Shot_on_green_is_putting(int shotNumber, decimal distance)
    {
        var result = ShotCategorizer.Categorize(shotNumber, 4, Lie.Green, distance);
        Assert.Equal(Category.Putting, result);
    }

    [Theory]
    [InlineData(Lie.Rough, 15)]
    [InlineData(Lie.Sand, 10)]
    [InlineData(Lie.Fairway, 30)]
    public void Shot_within_30_m_off_green_is_short_game(Lie lie, decimal distance)
    {
        var result = ShotCategorizer.Categorize(3, 4, lie, distance);
        Assert.Equal(Category.ShortGame, result);
    }

    [Theory]
    [InlineData(Lie.Fairway, 30.1)]
    [InlineData(Lie.Rough, 140)]
    [InlineData(Lie.Recovery, 200)]
    public void Shot_over_30_m_off_green_is_approach(Lie lie, decimal distance)
    {
        var result = ShotCategorizer.Categorize(2, 4, lie, distance);
        Assert.Equal(Category.Approach, result);
    }
}