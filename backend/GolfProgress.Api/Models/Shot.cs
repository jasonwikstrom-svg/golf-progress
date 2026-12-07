namespace GolfProgress.Api.Models;

public class Shot
{
    public int Id { get; set; }
    public int HoleId { get; set; }
    public int ShotNumber { get; set; }
    public decimal DistanceToHoleM { get; set; }
    public Lie Lie { get; set; }
    public Category Category { get; set; }
    public bool Penalty { get; set; }
    
    public Hole Hole { get; set; } = null!;
}