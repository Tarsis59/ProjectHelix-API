// src/ProjectHelix.Api/Controllers/AuthController.cs
using Microsoft.AspNetCore.Mvc;
using ProjectHelix.Application.Interfaces.Persistence;
using ProjectHelix.Application.Services;
using ProjectHelix.Domain.Entities;
using System.Threading.Tasks;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;

    public AuthController(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        IJwtTokenGenerator jwtTokenGenerator)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _jwtTokenGenerator = jwtTokenGenerator;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest request)
    {
        var existingUser = await _userRepository.GetByEmailAsync(request.Email);
        if (existingUser != null)
        {
            return BadRequest("User with this email already exists.");
        }

        var hashedPassword = _passwordHasher.HashPassword(request.Password);

        // "Member" é a role padrão para novos usuários.
        var user = new User(request.FullName, request.Email, hashedPassword, "Member");

        await _userRepository.AddAsync(user);

        return Ok(new { message = "User registered successfully." });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        var user = await _userRepository.GetByEmailAsync(request.Email);
        if (user == null || !_passwordHasher.VerifyPassword(request.Password, user.PasswordHash))
        {
            return Unauthorized("Invalid email or password.");
        }

        var token = _jwtTokenGenerator.GenerateToken(user);

        var response = new AuthResponse
        {
            Id = user.Id,
            FullName = user.FullName,
            Email = user.Email,
            Token = token
        };

        return Ok(response);
    }
}