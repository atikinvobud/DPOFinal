using Backend.Services;
using Backend.Share;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers;

[ApiController]
[Route("user")]

public class UserController : ControllerBase
{
    private readonly IAuthorizationServic _authService;

    public UserController(IAuthorizationServic authService)
    {
        _authService = authService;
    }

    [HttpGet("GetAllDoctors")]
    public async Task<IActionResult> GetAllDoctors()
    {
        var result = await _authService.GetDoctorsAsync();
        return result.ToHttpResult();
    }
    [HttpGet("userInfo")]
    [Authorize]
    public async Task<IActionResult> GetUserInfo(Guid userId)
    {
        var result = await _authService.GetUserInfoAsync(userId);
        return result.ToHttpResult();
    }
}