using System.Data;
using Back.Dtos;
using Back.Services;
using Backend.Share;
using Microsoft.AspNetCore.Mvc;

namespace Back.Controllers;

[ApiController]
[Route("medicine")]
public class MedicineController : ControllerBase
{
    private readonly IMedicineService medicineService;
    public MedicineController(IMedicineService medicineService)
    {
        this.medicineService = medicineService;
    }
    [HttpGet("")]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await medicineService.GetAll());
    }
    
    [HttpPost("create")]
    public async Task<IActionResult> Create([FromBody] PostMedicineDTO postMedicineDTO)
    {
        return Ok(await medicineService.Create(postMedicineDTO));
    }

    [HttpPut("Update")]
    public async Task<IActionResult> Update([FromBody] PutMedicineDTO putMedicineDTO)
    {
        var result = await medicineService.Update(putMedicineDTO);
        return result.ToHttpResult();
    }

    [HttpDelete("Delete")]
    public async Task<IActionResult> Delete([FromBody] DeleteMedicineDTO deleteMedicineDTO)
    {
        var result = await medicineService.Delete(deleteMedicineDTO);
        return result.ToHttpResult();
    }
}