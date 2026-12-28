using GolfProgress.Api.Models;

namespace GolfProgress.Api.Services.StrokesGained;

/// <summary>
/// Returns the PGA Tour baseline: avarage strokes to hole from a position.
/// </summary>
public interface IExpectedStrokesProvider
{
    decimal GetExpected(Lie lie, decimal distanceM);
}