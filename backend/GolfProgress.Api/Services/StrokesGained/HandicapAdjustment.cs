namespace GolfProgress.Api.Services.StrokesGained;


/// <summary>
/// Adjusts the pro expected strokes to a handicap level.
/// Only the part above one stroke is scaled, since every hole-out needs at least one stroke.
/// </summary>
/// <param name="proExpected">Expected strokes to hole out for a PGA Tour player.</param>
/// <param name="handicap">The player's handicap. Negative values are plus handicaps.</param>
/// <returns>Expected strokes to hole out for a player with the given handicap.</returns>
public static class HandicapAdjustment
{
    public const decimal ExcessPerHandicap = 0.02m;
    
    public static decimal Apply(decimal proExpected, decimal handicap) =>
        1 + (proExpected - 1) * (1 + ExcessPerHandicap * handicap);
}