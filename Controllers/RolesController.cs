using BlumbitMktC.Dto;
using BlumbitMktC.Entities;
using BlumbitMktC.Services;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BlumbitMktC.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RolesController(RolesService rolesService, IValidator<CreateRolDto> createRolValidator) : ControllerBase
    {
        private readonly RolesService _rolesService = rolesService;
        private readonly IValidator<CreateRolDto> _createRolValidator = createRolValidator;

        [HttpGet]
        [Authorize]
        public async Task<ActionResult<IEnumerable<RolResponseDto>>> GetAllRoles()
        {
            var roles = await _rolesService.GetAllRoles();
            return Ok(roles);
        }

        [HttpGet("{id}")]
        [Authorize]
        public async Task<ActionResult<IEnumerable<RolResponseDto>>> GetRolById(int id)
        {
            var roles = await _rolesService.GetRolById(id); // new Roles {}
            return Ok(roles);
        }

        [HttpPost]
        [Authorize(Roles = "ADMIN")]
        public async Task<ActionResult<Roles>> CreateRol([FromBody] CreateRolDto rol)
        {
            var validationResult = await _createRolValidator.ValidateAsync(rol);
            if (!validationResult.IsValid)
            {
                foreach (var error in validationResult.Errors)
                {
                    ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
                }
                return ValidationProblem(ModelState);
            }
            var createdRol = await _rolesService.CreateRol(rol);
            return CreatedAtAction(nameof(GetRolById), new { id = createdRol.Id}, createdRol);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "ADMIN")]
        public async Task<ActionResult<IEnumerable<RolResponseDto>>> UpdateRol(int id, [FromBody] UpdateRolDto rol)
        {
            var updatedRol = await _rolesService.UpdateRol(id, rol);
            return Ok(updatedRol);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "ADMIN")]
        public async Task<IActionResult> DeleteRol(int id)
        {
            await _rolesService.DeleteRol(id);
            return NoContent();
        }

    }
}
