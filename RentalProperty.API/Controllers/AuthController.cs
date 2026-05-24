using Microsoft.AspNetCore.Mvc;
using RentalProperty.Application.DTOs;
using RentalProperty.Application.Interfaces;

namespace RentalProperty.API.Controllers
{
    /// <summary>
    /// Authentication controller handling login and registration
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        /// <summary>
        /// User registration endpoint
        /// POST: api/auth/register
        /// </summary>
        [HttpPost("register")]
        public async Task<ActionResult<AuthResponseDto>> Register([FromBody] RegisterDto registerDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new ApiResponseDto<object>
                {
                    Success = false,
                    Message = "Invalid input data",
                    Errors = ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage))
                });
            }

            var result = await _authService.RegisterAsync(registerDto);
            return result.Success ? Ok(new ApiResponseDto<UserResponseDto?>
            {
                Success = true,
                Message = result.Message,
                Data = result.User
            }) : BadRequest(new ApiResponseDto<object>
            {
                Success = false,
                Message = result.Message
            });
        }

        /// <summary>
        /// User login endpoint
        /// POST: api/auth/login
        /// </summary>
        [HttpPost("login")]
        public async Task<ActionResult<AuthResponseDto>> Login([FromBody] LoginDto loginDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new ApiResponseDto<object>
                {
                    Success = false,
                    Message = "Invalid input data"
                });
            }

            var result = await _authService.LoginAsync(loginDto);
            return result.Success ? Ok(new ApiResponseDto<object>
            {
                Success = true,
                Message = result.Message,
                Data = new { token = result.Token, user = result.User }
            }) : Unauthorized(new ApiResponseDto<object>
            {
                Success = false,
                Message = result.Message
            });
        }

        /// <summary>
        /// Get user by ID endpoint
        /// GET: api/auth/user/{id}
        /// </summary>
        [HttpGet("user/{id}")]
        public async Task<ActionResult<ApiResponseDto<UserResponseDto>>> GetUser(int id)
        {
            var user = await _authService.GetUserByIdAsync(id);
            return user != null ? Ok(new ApiResponseDto<UserResponseDto>
            {
                Success = true,
                Message = "User retrieved successfully",
                Data = user
            }) : NotFound(new ApiResponseDto<object>
            {
                Success = false,
                Message = "User not found"
            });
        }
    }
}
