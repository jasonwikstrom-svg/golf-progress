namespace GolfProgress.Api.Models;

public class Round
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string CourseName { get; set; } = string.Empty;
    public DateTime Date { get; set; } = DateTime.UtcNow;
    public decimal HandicapAtTime { get; set; }
    
    public User User { get; set; } = null!;
    public List<Hole> Holes { get; set; } = [];
}