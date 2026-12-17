using System.ComponentModel.DataAnnotations;

namespace GolfProgress.Api.Dtos.Auth;

public record RegisterRequest(
    [Required, EmailAddress] string Email,
    [Required, MinLength(6)] string Password
    );