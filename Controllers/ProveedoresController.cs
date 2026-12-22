using BlumbitMktC.Dto;
using BlumbitMktC.Services;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BlumbitMktC.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProveedoresController(
    IProveedoresService service,
    IValidator<CreateProveedorDto> createValidator,
    IValidator<UpdateProveedorDto> updateValidator) : ControllerBase
{
    [HttpGet]
    [Authorize]
    public async Task<ActionResult<IEnumerable<ProveedorResponseDto>>> GetAll() => Ok(await service.GetAll());

    [HttpGet("{id:int}")]
    [Authorize]
    public async Task<ActionResult<ProveedorResponseDto>> GetById(int id) => Ok(await service.GetById(id));

    [HttpPost]
    [Authorize(Roles = "ADMIN")]
    public async Task<ActionResult<ProveedorResponseDto>> Create([FromBody] CreateProveedorDto dto)
    {
        var result = await createValidator.ValidateAsync(dto);
        if (!result.IsValid)
        {
            foreach (var error in result.Errors)
                ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
            return ValidationProblem(ModelState);
        }

        var created = await service.Create(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "ADMIN")]
    public async Task<ActionResult<ProveedorResponseDto>> Update(int id, [FromBody] UpdateProveedorDto dto)
    {
        var result = await updateValidator.ValidateAsync(dto);
        if (!result.IsValid)
        {
            foreach (var error in result.Errors)
                ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
            return ValidationProblem(ModelState);
        }

        return Ok(await service.Update(id, dto));
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "ADMIN")]
    public async Task<IActionResult> Delete(int id)
    {
        await service.Delete(id);
        return NoContent();
    }
}
