using System.Data;
using Back.Dtos;
using Back.Services;
using Backend.Share;
using Microsoft.AspNetCore.Mvc;

namespace Back.Controllers;

[ApiController]
[Route("specialization")]
public class SpecializationController : ControllerBase
{
    private readonly ISpecializationService specializationService;
    public SpecializationController(ISpecializationService specializationService)
    {
        this.specializationService = specializationService;
    }
    [HttpGet("")]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await specializationService.GetAll());
    }
    
    [HttpPost("create")]
    public async Task<IActionResult> Create([FromBody] PostSpecaializationDTO postSpecaializationDTO)
    {
        return Ok(await specializationService.Create(postSpecaializationDTO));
    }

    [HttpPut("Update")]
    public async Task<IActionResult> Update([FromBody] PutSpecializationDTO putSpecializationDTO)
    {
        var result = await specializationService.Update(putSpecializationDTO);
        return result.ToHttpResult();
    }

    [HttpDelete("Delete")]
    public async Task<IActionResult> Delete([FromBody] DeleteSpecializationDTO deleteSpecializationDTO)
    {
        var result = await specializationService.Delete(deleteSpecializationDTO);
        return result.ToHttpResult();
    }
}