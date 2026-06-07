using Microsoft.AspNetCore.Mvc;
using Nauka3.DTOs;
using Nauka3.Exceptions;
using Nauka3.Service;

namespace Nauka3.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentController(IStudentService service) : ControllerBase
{

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        return Ok(await service.GetAllAsync(cancellationToken));
    }
    
    
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById([FromRoute] int id, CancellationToken cancellationToken)
    {
        try
        {
            return Ok(await service.GetByIdAsync(id, cancellationToken));
        }
        catch (NotFoundException nfe)
        {
            return NotFound(nfe.Message);
            
        }
        
    }
    
    
    [HttpPost]
    public async Task<IActionResult> AddAsync([FromBody] CreateStudentRequest request, CancellationToken cancellationToken)
    {
        var student = await service.AddAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new {id = student.Id}, student);
    }
    
    
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateAsync([FromRoute] int id, [FromBody] UpdateStudentRequest request, CancellationToken cancellationToken )
    {
        try
        {
            await service.UpdateAsync(id, request, cancellationToken);
            return NoContent();
        }
        catch (NotFoundException nfe)
        {
            return NotFound(nfe.Message);
            
        }
    }
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete([FromRoute] int id, CancellationToken cancellationToken)
    {
        try
        {
            await service.DeleteAsync(id, cancellationToken);
            return NoContent();
        }
        catch (NotFoundException nfe)
        {
            return NotFound(nfe.Message);
            
        }
    }
    
}