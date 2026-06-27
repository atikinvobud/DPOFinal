using System.Data;
using Back.Dtos;
using Back.Services;
using Backend.Share;
using Microsoft.AspNetCore.Mvc;

namespace Back.Controllers;

[ApiController]
[Route("status")]
public class StatusController : ControllerBase
{
    private readonly IStatusService statusService;
    public StatusController(IStatusService statusService)
    {
        this.statusService = statusService;
    }
    [HttpGet("")]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await statusService.GetAll());
    }
    
    [HttpPost("create")]
    public async Task<IActionResult> Create([FromBody] PostStatusDTO postStatusDTO)
    {
        return Ok(await statusService.Create(postStatusDTO));
    }

    [HttpPut("Update")]
    public async Task<IActionResult> Update([FromBody] PutStatusDTO putStatusDTO)
    {
        var result = await statusService.Update(putStatusDTO);
        return result.ToHttpResult();
    }

    [HttpDelete("Delete")]
    public async Task<IActionResult> Delete([FromBody] DeleteStatusDTO deleteStatusDTO)
    {
        var result = await statusService.Delete(deleteStatusDTO);
        return result.ToHttpResult();
    }
}