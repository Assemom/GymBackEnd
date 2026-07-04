using System.Security.Claims;
using GymBackEnd.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace GymBackEnd.Controllers;

[ApiController]
[Route("api/account")]
[Authorize]
public class AccountController : ControllerBase
{
    private readonly UserManager<IdentityUser> _userManager;

    public AccountController(UserManager<IdentityUser> userManager)
    {
        _userManager = userManager;
    }

    [HttpGet("me")]
    public async Task<ActionResult<UserInfo>> GetProfile()
    {
        var user = await _userManager.FindByIdAsync(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        if (user == null) return NotFound();
        var fullName = User.FindFirstValue(ClaimTypes.Name) ?? user.UserName!;
        return Ok(new UserInfo(user.Id, user.Email!, fullName));
    }

    [HttpPut("me")]
    public async Task<ActionResult<UserInfo>> UpdateProfile(UpdateProfileRequest request)
    {
        var user = await _userManager.FindByIdAsync(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        if (user == null) return NotFound();

        var claims = await _userManager.GetClaimsAsync(user);
        var nameClaim = claims.FirstOrDefault(c => c.Type == ClaimTypes.Name);
        if (nameClaim != null)
            await _userManager.ReplaceClaimAsync(user, nameClaim, new Claim(ClaimTypes.Name, request.FullName));
        else
            await _userManager.AddClaimAsync(user, new Claim(ClaimTypes.Name, request.FullName));

        return Ok(new UserInfo(user.Id, user.Email!, request.FullName));
    }
}
