using BlumbitMktC.Dto;
using BlumbitMktC.Services;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BlumbitMktC.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CategoriasController(
    ICategoriasService categoriasService,
    IValidator<CreateCategoriaDto> createCategoriaValidator,
    IValidator<UpdateCategoriaDto> updateCategoriaValidator) : ControllerBase
{
    private readonly ICategoriasService _categoriasService = categoriasService;
    private readonly IValidator<CreateCategoriaDto> _createCategoriaValidator = createCategoriaValidator;
    private readonly IValidator<UpdateCategoriaDto> _updateCategoriaValidator = updateCategoriaValidator;

    [HttpGet]
    [Authorize]
    public async Task<ActionResult<IEnumerable<CategoriaResponseDto>>> GetAllCategorias()
    {
        var categorias = await _categoriasService.GetAllCategorias();
        return Ok(categorias);
    }

    [HttpGet("{id:int}")]
    [Authorize]
    public async Task<ActionResult<CategoriaResponseDto>> GetCategoriaById(int id)
    {
        var categoria = await _categoriasService.GetCategoriaById(id);
        return Ok(categoria);
    }

    [HttpPost]
    [Authorize(Roles = "ADMIN")]
    public async Task<ActionResult<CategoriaResponseDto>> CreateCategoria([FromBody] CreateCategoriaDto dto)
    {
        var validationResult = await _createCategoriaValidator.ValidateAsync(dto);
        if (!validationResult.IsValid)
        {
            foreach (var error in validationResult.Errors)
            {
                ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
            }

            return ValidationProblem(ModelState);
        }

        var created = await _categoriasService.CreateCategoria(dto);
        return CreatedAtAction(nameof(GetCategoriaById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "ADMIN")]
    public async Task<ActionResult<CategoriaResponseDto>> UpdateCategoria(
        int id,
        [FromBody] UpdateCategoriaDto dto)
    {
        var validationResult = await _updateCategoriaValidator.ValidateAsync(dto);
        if (!validationResult.IsValid)
        {
            foreach (var error in validationResult.Errors)
            {
                ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
            }

            return ValidationProblem(ModelState);
        }

        var updated = await _categoriasService.UpdateCategoria(id, dto);
        return Ok(updated);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "ADMIN")]
    public async Task<IActionResult> DeleteCategoria(int id)
    {
        await _categoriasService.DeleteCategoria(id);
        return NoContent();
    }
}
