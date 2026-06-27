using Backend.DTOs;
using Backend.Services;
using Backend.Share;
using BackEnd.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers;

[ApiController]
[Route("doctor/schedule")]
public class DoctorScheduleController
    : ControllerBase
{
    private readonly
        IDoctorScheduleService
        _service;

    private readonly ITokenAccessor _tokenAccessor;
    public DoctorScheduleController(
        IDoctorScheduleService service,
        ITokenAccessor tokenAccessor)
    {
        _service = service;
        _tokenAccessor = tokenAccessor;
    }

    [HttpPost]
    public async Task<IActionResult>
        Create(
            CreateDoctorScheduleDTO dto)
    {
        var result =
            await _service.Create(dto);

        return result.ToHttpResult();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult>
        Delete(Guid id, DeleteDoctorScheduleDTO deleteDoctorScheduleDTO)
    {
        var result =
            await _service.Delete(
                id,
                deleteDoctorScheduleDTO);

        return result.ToHttpResult();
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult>
        Get()
    {
        Guid? userId =
            _tokenAccessor.GetUserId();

        var check =
            Result<bool>.CheckToken(
                userId);

        if (!check.IsSuccess)
            return check.ToHttpResult();

        var result =
            await _service.GetSchedules(
                userId!.Value);

        return result.ToHttpResult();
    }
    [HttpPut("update")]
    [Authorize]
    public async Task<IActionResult> Update([FromBody] PutDoctorScheduleDTO putDoctorScheduleDTO)
    {
        var result = await _service.Update(putDoctorScheduleDTO);
        return result.ToHttpResult();
    }

    [HttpGet("GetAll")]
    public async Task<IActionResult> GetAll()
    {
        var result = await _service.GetAll();
        return result.ToHttpResult();
    }
}