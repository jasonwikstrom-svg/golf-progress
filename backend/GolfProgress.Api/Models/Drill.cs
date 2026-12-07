namespace GolfProgress.Api.Models;

public class Drill
{
    public int Id { get; set; }
    public Category Category { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}