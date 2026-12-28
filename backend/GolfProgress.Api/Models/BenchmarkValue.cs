namespace GolfProgress.Api.Models;

public class BenchmarkValue
{
    public int Id { get; set; }
    public int HandicapLevel { get; set; }
    public Lie Lie { get; set; }
    public decimal DistanceM { get; set; }
    public decimal ExpectedStrokes { get; set; }
}