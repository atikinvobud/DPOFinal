
using Backend.DTOs;
using Backend.Services;
using Backend.Share;
using BackEnd.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers;
[ApiController]
[Route("slots")]
public class SlotController : ControllerBase
{
    private readonly ISlotService _service;
    private readonly ITokenAccessor _tokenAccessor;
    public SlotController(
        ISlotService service, ITokenAccessor tokenAccessor)
    {
        _service = service;
        _tokenAccessor = tokenAccessor;
    }

    [HttpPost("generate")]
    [Authorize]
    public async Task<IActionResult> Generate(
        [FromBody]
        GenerateSlotsDTO dto)
    {
        var result =
            await _service
                .GenerateSlots(dto);

        return result.ToHttpResult();
    }

    [HttpPost("book")]
    public async Task<IActionResult> BookSlot(
        [FromBody] BookSlotDTO dto)
    {
         Guid? userId =
            _tokenAccessor.GetUserId();

        var check =
            Result<bool>.CheckToken(
                userId);

        if (!check.IsSuccess)
            return check.ToHttpResult();
        var result =
            await _service.BookSlot(dto,userId!.Value);

        return result.ToHttpResult();
    }

    [HttpPost("medicine")]
    public async Task<IActionResult>
        AddMedicine(
            [FromBody] AddMedicineDTO dto)
    {
        var result =
            await _service
                .AddMedicine(dto);

        return result.ToHttpResult();
    }

    [HttpPatch("status")]
    public async Task<IActionResult>
        ChangeStatus(
            [FromBody]
            ChangeSlotStatusDTO dto)
    {
        var result =
            await _service
                .ChangeStatus(dto);

        return result.ToHttpResult();
    }

    [HttpGet]
    public async Task<IActionResult>
        GetSlots(
            [FromQuery]
            SlotFilterDTO filter)
    {
        var result =
            await _service
                .GetSlots(filter);

        return result.ToHttpResult();
    }

    [HttpGet("mySlots")]
    [Authorize]
    public async Task<IActionResult> GetMySlotd()
    {
        Guid? userId = _tokenAccessor.GetUserId();
        var check =Result<bool>.CheckToken(userId);
        if (!check.IsSuccess) return check.ToHttpResult();
        var result = await _service.GetMySlots(userId!.Value);
        return result.ToHttpResult();
    }
    [HttpDelete("delete")]
    [Authorize]
    public async Task<IActionResult> Delete([FromBody] DeleteSlotDTO dto)
    {
        var result = await _service.DeleteSlot(dto);
        return result.ToHttpResult();
    }
    [HttpGet("doctorsSlots")]
    [Authorize]
    public async Task<IActionResult> GetDoctorsSlots()
    {
        Guid? userId = _tokenAccessor.GetUserId();
        var check =Result<bool>.CheckToken(userId);
        if (!check.IsSuccess) return check.ToHttpResult();
        var result = await _service.GetDoctorSlots(userId!.Value);
        return result.ToHttpResult();
    }
    [HttpPatch("conclusion")]
    [Authorize]
    public async Task<IActionResult> UpdateConclusion([FromBody] PutOverAllDTO putOverAllDTO)
    {
        var result = await _service.UpdateOverAll(putOverAllDTO);
        return result.ToHttpResult();
    }
}