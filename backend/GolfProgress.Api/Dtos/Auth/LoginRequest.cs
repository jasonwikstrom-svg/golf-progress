using System.ComponentModel.DataAnnotations;

namespace GolfProgress.Api.Dtos.Auth;

public record LoginRequest(
    [Required, EmailAddress] string Email,
    [Required] string Password
    );