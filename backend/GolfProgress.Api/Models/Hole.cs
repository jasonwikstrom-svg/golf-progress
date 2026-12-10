namespace GolfProgress.Api.Models;

public class Hole
{
    public int Id { get; set; }
    public int RoundId { get; set; }
    public int HoleNumber { get; set; }
    public int Par { get; set; }
    
    public Round Round { get; set; } = null!;
    public List<Shot> Shots { get; set; } = [];
}