using GolfProgress.Api.Models;

namespace GolfProgress.Api.Services;

public static class ShotCategorizer
{
    public const decimal ShortGameMaxM = 30;

    public static Category Categorize(int shotNumber, int par, Lie lie, decimal distanceToHoleM)
    {
        if (lie == Lie.Green) return Category.Putting;
        if (shotNumber == 1 && par >= 4) return Category.Tee;
        if (distanceToHoleM <= ShortGameMaxM) return Category.ShortGame;
        return Category.Approach;
    }
}