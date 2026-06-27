using Backend.DTOs;
using Backend.Share;

namespace Backend.Services;

public interface IAuthorizationServic
{
    Task<Result<List<GetDoctorDTO>>> GetDoctorsAsync();
    Task<Result<GetuserInfo>> GetUserInfoAsync(Guid userId);
    Task<Result<Guid?>> RegistrUser(RegistrDTO registrDTO);
    Task<Result<AnswerLoginDTO>> Login(LoginDTO loginDTO);
    Task<Result<bool>> Logout(Guid id);
    Task<Result<ChangeTokenDTO>> RefreshToken(Guid id);
    Task<bool> ChangePassword(string login, string newPassword);
}