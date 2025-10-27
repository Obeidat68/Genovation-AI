using System.ComponentModel.DataAnnotations;

namespace GenovationAiTask.Application.DTOs;

public class LoginRequest
{
    [Required]
    [MinLength(1)]
    public string Username { get; set; } = string.Empty;
    
    [Required]
    [MinLength(1)]
    public string Password { get; set; } = string.Empty;
}

