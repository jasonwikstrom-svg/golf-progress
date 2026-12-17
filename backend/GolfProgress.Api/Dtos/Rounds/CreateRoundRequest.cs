using System.ComponentModel.DataAnnotations;

namespace GolfProgress.Api.Dtos.Rounds;

public record CreateRoundRequest(
    [Required, MaxLength(100)] string CourseName,
    DateOnly Date,
    [Required] int[] Pars
);