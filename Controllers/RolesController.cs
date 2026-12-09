using BlumbitMktC.Dto;
using BlumbitMktC.Entities;
using BlumbitMktC.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BlumbitMktC.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RolesController(RolesService rolesService) : ControllerBase
    {
        private readonly RolesService _rolesService = rolesService;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<RolResponseDto>>> GetAllRoles()
        {
            var roles = await _rolesService.GetAllRoles();
            return Ok(roles);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<IEnumerable<RolResponseDto>>> GetRolById(int id)
        {
            var roles = await _rolesService.GetRolById(id); // new Roles {}
            return Ok(roles);
        }

        [HttpPost]
        public async Task<ActionResult<Roles>> CreateRol([FromBody] CreateRolDto rol)
        {
            var createdRol = await _rolesService.CreateRol(rol);
            return CreatedAtAction(nameof(GetRolById), new { id = createdRol.Id}, createdRol);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<IEnumerable<RolResponseDto>>> UpdateRol(int id, [FromBody] UpdateRolDto rol)
        {
            var updatedRol = await _rolesService.UpdateRol(id, rol);
            return Ok(updatedRol);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRol(int id)
        {
            await _rolesService.DeleteRol(id);
            return NoContent();
        }

    }
}
