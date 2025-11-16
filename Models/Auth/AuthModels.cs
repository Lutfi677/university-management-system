using System.ComponentModel.DataAnnotations;

namespace UniversitySystem.Models.Auth
{

    public class LoginRequest
    {
        [Required] 
        [EmailAddress] 
        public string Email { get; set; } =  string.Empty;

        [Required] 
        [MinLength(6)] 
        public string Password { get; set; } = string.Empty;

    }

    public class RegisterRequest
    {
        [Required] 
        [EmailAddress] 
        public string Email { get; set; } = string.Empty;

        [Required] 
        [MinLength(6)] 
        public string Password { get; set; } = string.Empty;

        [Required] 
        public string FirstName { get; set; } = string.Empty;

        [Required] 
        public string LastName { get; set; } = string.Empty;

        [Required] 
        public string Role { get; set; } = "student";

        public int? DepartmentId { get; set; }
        public string? StudentNumber { get; set; }
        
    }

    public class AuthResponse
    {
        public string AccessToken { get; set; } = string.Empty;
        public string RefreshToken { get; set; } = string.Empty;
        public string UserId { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public DateTime ExpiresAt { get; set; }
    }
}