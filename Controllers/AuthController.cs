using Microsoft.AspNetCore.Mvc;
using UniversitySystem.Models.Auth;
using UniversitySystem.Services.Interfaces;

namespace UniversitySystem.Controllers
{

    
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly ISupabaseService _supabaseService;
        private readonly ILogger<AuthController> _logger;

        public AuthController(ISupabaseService supabaseService, ILogger<AuthController> logger)
        {
            _supabaseService = supabaseService;
            _logger = logger;
        }

        [HttpPost("login")]
        public async Task<ActionResult<AuthResponse>> Login([FromBody] LoginRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var response = await _supabaseService.LoginAsync(request);

                _logger.LogInformation("User {Email} logged in successfully", request.Email);
                return Ok(response);
            }
            catch (UnauthorizedAccessException ex)
            {
                _logger.LogWarning("Login failed for user {Email}: {Message}", request.Email, ex.Message);
                return Unauthorized(new { message = "Invalid email or password" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,"Unexpected error occurred during login for user {Email}", request.Email);
                return StatusCode(500, new { message = "Internal server error" });
            }
        }

        [HttpPost("register")]
        public async Task<ActionResult<AuthResponse>> Register([FromBody] RegisterRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var response = await _supabaseService.RegisterAsync(request);
                _logger.LogInformation("User {Email} registered successfully", request.Email);
                return Ok(response);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning("Registration failed for user {Email}: {Message}", request.Email, ex.Message);
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error occured during registration for user {Email}", request.Email);
                return StatusCode(500, new { message = "An error occured during registration" });
            }
        }

        [HttpPost("logout")]
        public async Task<ActionResult> Logout()
        {
            try
            {
                var success = await _supabaseService.LogoutAsync();
                if (success)
                {
                    return Ok(new {message = "Logged out successfully"});
                }
                return BadRequest(new { message = "Logout failed" });
            }
            catch (Exception ex)
            {
               _logger.LogError(ex,"Error during logout");
               return StatusCode(500, new { message = "An error occured during logout" });
            }
        }

        [HttpPost("verify")]
        public async Task<ActionResult> VerifyToken([FromBody] string token)
        {
            try
            {
                var isValid = await _supabaseService.VerifyTokenAsync(token);
                if (isValid)
                {
                    return Ok(new { valid = true });
                }
                return Unauthorized(new { valid = false });
            }
            catch (Exception ex)
            {
              _logger.LogError(ex, "Error during token verification");
              return StatusCode(500, new { message = "An error occured during token verification" });
            }
        }

        [HttpGet("userid")]
        public async Task<ActionResult> GetUserId()
        {
            try
            {
                var authHeader = Request.Headers["Authorization"].FirstOrDefault();

                if (string.IsNullOrEmpty(authHeader) || !authHeader.StartsWith("Bearer"))
                {
                    return Unauthorized(new { message = "Missing or invalid authorization header" });
                }
                
                var token = authHeader.Substring("Bearer ".Length).Trim();

                // FIX: Changed variable name from 'success' to 'userId' for clarity - it contains user ID, not a boolean
                var userId = await _supabaseService.GetUserIdFromTokenAsync(token);

                // FIX: Check if userId is null/empty instead of ModelState.IsValid
                // ModelState is validated before method execution, not after the service call
                if (!string.IsNullOrEmpty(userId))
                {
                    // FIX: Use C# shorthand syntax when property name matches variable name
                    return Ok(new { userId });
                }

                // FIX: Return Unauthorized instead of BadRequest when token is invalid or user not found
                return Unauthorized(new { message = "Invalid token or user not found" });
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Unexpected error occurred during getting user id");
                return StatusCode(500, new { message = "An error occurred while retrieving user ID" });
            }
        }

        [HttpGet("me")]
        public async Task<ActionResult<AuthResponse>> GetCurrentUser()
        {
            try
            {
                // Extract token from Authorization header for stateless authentication
                var authHeader = Request.Headers["Authorization"].FirstOrDefault();

                if (string.IsNullOrEmpty(authHeader) || !authHeader.StartsWith("Bearer "))
                {
                    return Unauthorized(new { message = "Missing or invalid Authorization header" });
                }

                // Extract the token after "Bearer "
                var token = authHeader.Substring("Bearer ".Length).Trim();

                // Validate token and get user information
                var currentUser = await _supabaseService.GetUserFromTokenAsync(token);

                if (currentUser != null)
                {
                    _logger.LogInformation("Successfully retrieved current user: {UserId}", currentUser.UserId);
                    return Ok(currentUser);
                }

                // If user not found or token invalid, return Unauthorized
                return Unauthorized(new { message = "Invalid token or user not found" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving current user");
                return StatusCode(500, new { message = "An error occurred while retrieving current user" });
            }
        }


    }
}