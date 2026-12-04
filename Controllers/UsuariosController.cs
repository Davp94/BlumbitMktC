using BlumbitMktC.Data;
using BlumbitMktC.Dto;
using BlumbitMktC.Entities;
using BlumbitMktC.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BlumbitMktC.Controllers
{
    [Route("api/usuarios")]
    [ApiController]
    public class UsuariosController(IUsuariosService usuarioService) : ControllerBase
    {
        private readonly IUsuariosService _usuarioService = usuarioService;

        [HttpGet]
        public async Task<ActionResult<UsuarioDto>> GetAllusuarios()
        {
            var usuario = await _usuarioService.GetAllUsuarios();
            return Ok(usuario);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<UsuarioDto>> GetUsuarioById(int id)
        {
            var usuario = await _usuarioService.GetUsuarioById(id);
            return Ok(usuario);
        }

        [HttpPost]
        public async Task<ActionResult<UsuarioDto>> CreateUsuario([FromBody] CreateUsuarioDto usuarioDto)
        {

            return CreatedAtAction(null, await _usuarioService.CreateUsuario(usuarioDto));
        }
    }
}
