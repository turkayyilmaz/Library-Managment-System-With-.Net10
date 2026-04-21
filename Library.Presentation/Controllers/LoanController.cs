using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Library.Entities.DTO;
using Library.Services;
using Microsoft.AspNetCore.Mvc;
//using Library.Presentation.Models;

namespace Library.Presentation.Controllers;

[Route("api/[controller]")]
[ApiController]
public class LoanController : ControllerBase
{
    private readonly IServiceManager _service;
    public LoanController(IServiceManager service)
    {
        _service = service;
    }
    [HttpGet("")]
    public async Task<IActionResult> GetLoans()
    {
        var entities = await _service.LoanService.SGetLoansAsync(false);
        return Ok(entities);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetLoan(int id)
    {
        var entity = await _service.LoanService.SGetLoanAsync(id, false);
        return Ok(entity);
    }

    [HttpPost("")]
    public async Task<IActionResult> CreateLoan(LoanCreateDto model)
    {
        if (model is null)
            throw new ArgumentNullException("model boş olamaz.");
        await _service.LoanService.SCreateLoanAsync(model);
        return StatusCode(201, model);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateLoan(int id, [FromBody] LoanUpdateDto model)
    {
        if (model is null)
            throw new ArgumentNullException("model boş olamaz.");
        await _service.LoanService.SUpdateLoan(id, model, false);
        return StatusCode(204, model);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteLoan(int id)
    {
        await _service.LoanService.SDeleteLoan(id, false);
        return NoContent();
    }
}
