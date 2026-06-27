using Backend.DTOs;
using Backend.Models.Entities;


namespace Backend.Extensions;

public static class AuthorizationExtension
{
    public static User ToEntity(this RegistrDTO dto)
    {
        return new User()
        {
            Id = Guid.NewGuid(),
            Email = dto.Email,
            HashPassword = dto.Password,
            FullName = dto.FullName,
        };
    }


    public static T With<T>(this T obj, Action<T> setter)
    {
        setter(obj);
        return obj;
    }

    public static GetDoctorDTO ToDoctor(this User user)
    {
        return new GetDoctorDTO()
        {
            Id = user.Doctor!.Id,
            FullName = user.FullName,
            Email = user.Email
        };
    }
    public static GetuserInfo CreateUserInfo(this User user)
    {
        return new GetuserInfo()
        {
            userId = user.Id,
            Email = user.Email,
            Fullname = user.FullName,
            PhoneNumber =user.Patient!.Phone
        };
    }
}