using System.Security.Claims;
using GymBackEnd.DTOs;
using GymBackEnd.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace GymBackEnd.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly UserManager<IdentityUser> _userManager;
    private readonly TokenService _tokenService;

    public AuthController(UserManager<IdentityUser> userManager, TokenService tokenService)
    {
        _userManager = userManager;
        _tokenService = tokenService;
    }

    [HttpPost("register")]
    public async Task<ActionResult<AuthResponse>> Register(RegisterRequest request)
    {
        var user = new IdentityUser { UserName = request.Email, Email = request.Email };
        var result = await _userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded)
            return BadRequest(new { message = string.Join(", ", result.Errors.Select(e => e.Description)) });

        await _userManager.AddClaimAsync(user, new Claim(ClaimTypes.Name, request.FullName));

        var token = _tokenService.GenerateToken(user, request.FullName);
        return Ok(new AuthResponse(token, new UserInfo(user.Id, user.Email, request.FullName)));
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login(LoginRequest request)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);
        if (user == null || !await _userManager.CheckPasswordAsync(user, request.Password))
            return Unauthorized(new { message = "Invalid email or password" });

        var fullName = (await _userManager.GetClaimsAsync(user)).FirstOrDefault(c => c.Type == System.Security.Claims.ClaimTypes.Name)?.Value ?? user.UserName!;
        var token = _tokenService.GenerateToken(user, fullName);
        return Ok(new AuthResponse(token, new UserInfo(user.Id, user.Email!, fullName)));
    }
}
