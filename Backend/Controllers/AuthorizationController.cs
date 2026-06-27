using Backend.DTOs;
using Backend.Services;
using Backend.Share;
using BackEnd.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers;

[ApiController]
[Route("auth")]
public class AuthorizationController
    : ControllerBase
{
    private readonly IAuthorizationServic _authorizationService;

    private readonly ITokenAccessor _tokenAccessor;

    public AuthorizationController(IAuthorizationServic authorizationService,ITokenAccessor tokenAccessor)
    {
        _authorizationService = authorizationService;
        _tokenAccessor = tokenAccessor;
    }

    [HttpPost("registr")]
    public async Task<IActionResult>Registr(RegistrDTO dto)
    {
        var result = await _authorizationService.RegistrUser(dto);
        return result.ToHttpResult();
    }

    [HttpPost("login")]
    public async Task<IActionResult>Login(LoginDTO dto)
    {
        var result =await _authorizationService.Login(dto);
        return result.ToHttpResult();
    }

    [HttpPost("logout")]
    [Authorize]
    public async Task<IActionResult>Logout()
    {
        Guid? id = _tokenAccessor.GetUserId();
        var result =Result<bool>.CheckToken(id);
        if (!result.IsSuccess)return result.ToHttpResult();
        result = await _authorizationService.Logout(id!.Value);
        return result.ToHttpResult();
    }

    [HttpPost("refresh")]
    public async Task<IActionResult>Refresh()
    {
        Guid? id = _tokenAccessor.GetUserId();
        var result = Result<bool>.CheckToken(id);
        if (!result.IsSuccess)return result.ToHttpResult();
        var response = await _authorizationService.RefreshToken(id!.Value);
        return response.ToHttpResult();
    }
}