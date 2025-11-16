using Supabase;
using Supabase.Gotrue;
using Supabase.Gotrue.Exceptions;
using UniversitySystem.Models.Auth;
using UniversitySystem.Services.Interfaces;

namespace UniversitySystem.Services.Implementations
{
    public class SupabaseService : ISupabaseService
    {
        private readonly Supabase.Client _supabaseClient;
        private readonly ILogger<SupabaseService> _logger;

        public SupabaseService(IConfiguration configuration, ILogger<SupabaseService> logger)
        {
            _logger = logger;
            
            var url = configuration["Supabase:Url"];
            var key = configuration["Supabase:AnonKey"];
            
            if (string.IsNullOrEmpty(url) || string.IsNullOrEmpty(key))
            {
                throw new InvalidOperationException("Supabase configuration is missing. Please check your user secrets.");
            }

            var options = new SupabaseOptions
            {
                AutoConnectRealtime = false
            };

            _supabaseClient = new Supabase.Client(url, key, options);
        }

        public async Task<AuthResponse> LoginAsync(LoginRequest request)
        {
            try
            {
                var session = await _supabaseClient.Auth.SignInWithPassword(request.Email, request.Password);

                if (!string.IsNullOrEmpty(session?.AccessToken) && session.User != null)
                {
                    // FIX: Extract RefreshToken to a variable with explicit type to satisfy nullable reference check
                    // The compiler needs confirmation that the result is non-nullable string after ?? operation
                    string refreshToken = session.RefreshToken ?? string.Empty;

                    return new AuthResponse
                    {
                        // FIX: AccessToken is checked above for null/empty, safe to use here
                        AccessToken = session.AccessToken,
                        // FIX: Using the pre-extracted non-nullable refreshToken variable
                        RefreshToken = refreshToken,
                        // FIX: User.ID can be null in Supabase library - use ?? to provide empty string fallback
                        UserId = session.User.Id ?? string.Empty,
                        Email = session.User.Email ?? string.Empty,
                        Role = GetUserRole(session.User.UserMetadata),
                        // FIX: ExpiresAt() is a method returning non-nullable DateTime - call it directly
                        ExpiresAt = session.ExpiresAt()
                    };
                }

                throw new UnauthorizedAccessException("Invalid credentials");
            }
            catch (GotrueException ex)
            {
                _logger.LogError(ex, "Login failed for user {Email}", request.Email);
                throw new UnauthorizedAccessException($"Login failed: {ex.Message}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Login failed for user {Email}", request.Email);
                throw new UnauthorizedAccessException($"Login failed: {ex.Message}");
            }
        }

        public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
        {
            try
            {
                var attributes = new Dictionary<string, object>
                {
                    { "first_name", request.FirstName },
                    { "last_name", request.LastName },
                    { "role", request.Role }
                };

                if (request.DepartmentId.HasValue)
                {
                    attributes.Add("department_id", request.DepartmentId.Value);
                }

                if (!string.IsNullOrEmpty(request.StudentNumber))
                {
                    attributes.Add("student_number", request.StudentNumber);
                }

                var options = new SignUpOptions
                {
                    Data = attributes
                };

                var session = await _supabaseClient.Auth.SignUp(request.Email, request.Password, options);

                if (session?.User != null)
                {
                    // FIX: Extract RefreshToken to a variable with explicit type to satisfy nullable reference check
                    // The compiler requires explicit confirmation that the result is non-nullable after ?? operation
                    string refreshToken = session.RefreshToken ?? string.Empty;

                    return new AuthResponse
                    {
                        // FIX: AccessToken can be null from Supabase SignUp - use ?? for empty string fallback
                        AccessToken = session.AccessToken ?? string.Empty,
                        // FIX: Using the pre-extracted non-nullable refreshToken variable
                        RefreshToken = refreshToken,
                        // FIX: User.Id can be null in Supabase library - use ?? to provide empty string fallback
                        UserId = session.User.Id ?? string.Empty,
                        Email = session.User.Email ?? string.Empty,
                        Role = request.Role,
                        // FIX: ExpiresAt() is a method returning non-nullable DateTime - call directly
                        ExpiresAt = session.ExpiresAt()
                    };
                }

                throw new InvalidOperationException("Registration failed");
            }
            catch (GotrueException ex)
            {
                _logger.LogError(ex, "Registration failed for user {Email}", request.Email);
                throw new InvalidOperationException($"Registration failed: {ex.Message}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Registration failed for user {Email}", request.Email);
                throw new InvalidOperationException($"Registration failed: {ex.Message}");
            }
        }

        public async Task<bool> LogoutAsync()
        {
            try
            {
                await _supabaseClient.Auth.SignOut();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Logout failed");
                return false;
            }
        }

        public async Task<bool> VerifyTokenAsync(string token)
        {
            try
            {
                // FIX: GetUser returns User object directly (not wrapped in a response) - check for null directly
                var user = await _supabaseClient.Auth.GetUser(token);
                return user != null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Token verification failed");
                return false;
            }
        }

        public async Task<string?> GetUserIdFromTokenAsync(string token)
        {
            try
            {
                // FIX: GetUser returns User object directly - access ID property from the User object
                var user = await _supabaseClient.Auth.GetUser(token);
                return user?.Id;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get user ID from token");
                return null;
            }
        }
        
        public async Task<AuthResponse?> GetUserFromTokenAsync(string token)
        {
            try
            {
                // Validate token and get user information from Supabase
                var user = await _supabaseClient.Auth.GetUser(token);

                if (user != null)
                {
                    // Note: When getting user from token, we don't receive a new session
                    // So RefreshToken will be empty and ExpiresAt will be a default estimate
                    return new AuthResponse
                    {
                        // Return the validated token back as AccessToken
                        AccessToken = token,
                        // RefreshToken is not provided when validating a token
                        RefreshToken = string.Empty,
                        // User.Id can be null in Supabase library - use ?? for safety
                        UserId = user.Id ?? string.Empty,
                        Email = user.Email ?? string.Empty,
                        Role = GetUserRole(user.UserMetadata),
                        // Estimate expiration time since we can't get it from token validation
                        // In production, consider decoding the JWT to get actual expiration
                        ExpiresAt = DateTime.UtcNow.AddHours(1)
                    };
                }

                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get user from token");
                return null;
            }
        }

        private string GetUserRole(Dictionary<string, object>? metadata)
        {
            // FIX: Simplified null check - metadata?.TryGetValue handles null safely without redundant check
            if (metadata?.TryGetValue("role", out var role) == true)
            {
                return role.ToString() ?? "student";
            }
            return "student";
        }
    }
}