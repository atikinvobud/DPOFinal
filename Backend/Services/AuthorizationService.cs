using Backend.DTOs;
using Backend.Models.Entities;
using Backend.Repositories;
using Backend.Share;
using Backend.Extensions;
using FluentValidation;
using Backend.Strategies;
using Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace Backend.Services;

public class AuthorizationService : IAuthorizationServic
{
    private readonly IEnumerable<IRegistrationStrategy> _strategies;
    private readonly IUSerRepository _userRepository;
    private readonly IHashService _hashService;
    private readonly IJwtService _jwtService;
    private readonly IRefreshTokenService _refreshTokenService;
    private readonly ICookieService _cookieService;
    private readonly Context _context;
    public AuthorizationService(IUSerRepository userRepository, IHashService hashService,  IJwtService jwtService, IRefreshTokenService refreshTokenService, ICookieService cookieService,  IEnumerable<IRegistrationStrategy> strategies, Context context)
    {
        _userRepository = userRepository;
        _hashService = hashService;
        _jwtService = jwtService;
        _refreshTokenService = refreshTokenService;
        _cookieService = cookieService;
        _strategies = strategies;
        _context = context;
    }
    public async Task<bool> ChangePassword(string login, string newPassword)
    {
        User? user = await _userRepository.GetUserByEmail(login);
        if (user == null) return false;
        newPassword = _hashService.Hash(newPassword);
        await _userRepository.UpdateUser(user, newPassword);
        return  true;
    }

    public async Task<Result<List<GetDoctorDTO>>> GetDoctorsAsync()
    {
        List<User> users = await _userRepository.GetAllUsers();
        List<GetDoctorDTO> dtos = new List<GetDoctorDTO>();
        foreach(var user in users)
        {
            if ((await GetRole(user.Email)) == "Doctor") dtos.Add(user.ToDoctor());
        }
        return Result<List<GetDoctorDTO>>.Success(dtos);
    }

    public async  Task<Result<GetuserInfo>> GetUserInfoAsync(Guid userId)
    {
        User? user = await _userRepository.GetUserInfo(userId);
        if(user is null) return Result<GetuserInfo>.Error(ErrorCode.UserNotFound);
        return Result<GetuserInfo>.Success(user.CreateUserInfo());
    }

    public async Task<Result<AnswerLoginDTO>> Login(LoginDTO loginDTO)
    {
        User? user = await _userRepository.GetUserByLogin(loginDTO.Login);
        if (user == null) return Result<AnswerLoginDTO>.Error(ErrorCode.UserNotFound);
        if (!_hashService.Verify(user!.HashPassword, loginDTO.Password)) return Result<AnswerLoginDTO>.Error(ErrorCode.WrongPassword);

        string token = _jwtService.GenerateToken(user, await GetRole(loginDTO.Login));
        string coockieName = _jwtService.GetCookieName();
        int ExpireMinutes = _jwtService.GetExpireMinutes();

        string refreshToken = await _refreshTokenService.CreateToken(user);
        bool flag = _cookieService.SetCookie(coockieName, refreshToken, 10);
        if (!flag) return Result<AnswerLoginDTO>.Error(ErrorCode.CookieError);
        AnswerLoginDTO answer = new AnswerLoginDTO().With(x => x.UserId = user.Id).With(x => x.Token = token).With(x => x.CookieName = coockieName).With(x => x.ExpireMinutes = ExpireMinutes);
        return Result<AnswerLoginDTO>.Success(answer);
    }

    public async Task<Result<bool>> Logout(Guid id)
    {
        string coockiename = _jwtService.GetCookieName();
        string? token = _cookieService.GetCookie(coockiename);
        if (token == null) return Result<bool>.Error(ErrorCode.NotFoundToken);
        bool flag = await _refreshTokenService.DeleteToken(token, id);
        if (!flag) return Result<bool>.Error(ErrorCode.DeleteTokenError);
        _cookieService.DeleteCookie(coockiename);
        return Result<bool>.Success(true);
    }

    public async Task<Result<ChangeTokenDTO>> RefreshToken(Guid id)
    {
         string coockiename = _jwtService.GetCookieName();
        string? token = _cookieService.GetCookie(coockiename);

        if (token == null) return Result<ChangeTokenDTO>.Error(ErrorCode.NotFoundToken);
        bool flag = await _refreshTokenService.IsTokenValid(token, id);
        if (!flag) return Result<ChangeTokenDTO>.Error(ErrorCode.InvalidRefreshToken);
        User? userEntity = await _userRepository.GetUser(id);
        if (userEntity == null) return Result<ChangeTokenDTO>.Error(ErrorCode.UserNotFound);
        string newRefreshToken = await _refreshTokenService.CreateToken(userEntity);
        string newAccessToken = _jwtService.GenerateToken(userEntity, await GetRole(userEntity.Email));
        flag = _cookieService.SetCookie(coockiename, newRefreshToken, 10);
        if (!flag) return Result<ChangeTokenDTO>.Error(ErrorCode.CookieError);
        return Result<ChangeTokenDTO>.Success(new ChangeTokenDTO{AccessToken = newAccessToken});
    }

    public async Task<Result<Guid?>> RegistrUser(RegistrDTO registrDTO)
    {
        User? existingUser = await _userRepository.GetUserByEmail(registrDTO.Email);
        if (existingUser != null)
        {
            return Result<Guid?>
                .Error(ErrorCode.RepeatLogin);
        }
        User user = new()
        {
            Id = Guid.NewGuid(),
            Email = registrDTO.Email,
            FullName = registrDTO.FullName,
            HashPassword =
                _hashService.Hash(
                    registrDTO.Password)
        };

        await _userRepository.CreateUser(user);

        var strategy =
            _strategies.FirstOrDefault(
                s => s.Role.Equals(
                    registrDTO.Role,
                    StringComparison.OrdinalIgnoreCase));

        if (strategy == null)
        {
            return Result<Guid?>.Error(ErrorCode.InvalidRole);
        }
        await strategy.CreateRoleEntityAsync(user,registrDTO);
        return Result<Guid?>.Success(user.Id);
    }
    private async Task<string> GetRole(string login)
    {
        var user = await _context.Users
            .Include(u => u.Admin)
            .Include(u => u.Doctor)
            .FirstOrDefaultAsync(u => u.Email == login);

        if (user!.Admin is not null)
            return "Admin";

        if (user.Doctor is not null)
            return "Doctor";

        return "Patient";
    }
}