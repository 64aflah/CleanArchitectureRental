using RentalProperty.Application.DTOs;

namespace RentalProperty.Application.Interfaces
{
    /// <summary>
    /// Interface for authentication service operations
    /// </summary>
    public interface IAuthService
    {
        /// <summary>
        /// Registers a new user
        /// </summary>
        Task<AuthResponseDto> RegisterAsync(RegisterDto registerDto);

        /// <summary>
        /// Authenticates user and returns JWT token
        /// </summary>
        Task<AuthResponseDto> LoginAsync(LoginDto loginDto);

        /// <summary>
        /// Gets user by email
        /// </summary>
        Task<UserResponseDto?> GetUserByEmailAsync(string email);

        /// <summary>
        /// Gets user by ID
        /// </summary>
        Task<UserResponseDto?> GetUserByIdAsync(int userId);
    }
}
