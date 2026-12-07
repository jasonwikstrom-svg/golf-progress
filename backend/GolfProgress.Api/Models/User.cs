namespace GolfProgress.Api.Models;

public class User
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public decimal Handicap { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public List<Round> Rounds { get; set; } = [];
}