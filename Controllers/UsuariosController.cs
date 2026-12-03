using BlumbitMktC.Data;
using BlumbitMktC.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BlumbitMktC.Controllers
{
    [Route("api/usuarios")]
    [ApiController]
    public class UsuariosController(AppDbContext context) : ControllerBase
    {
        private readonly AppDbContext _context = context;

        [HttpGet]
        public async Task<ActionResult<Usuarios>> GetAllusuarios()
        {
            var usuario = await _context.Usuarios.FindAsync(2);
            return Ok(usuario);
        }

        [HttpGet]
        public async Task<ActionResult<Usuarios>> GetUsuarioById()
        {
            var usuario = await _context.Usuarios.FindAsync(2);
            return Ok(usuario);
        }

        [HttpPost]
        public async Task<ActionResult<Usuarios>> CreateUsuario([FromBody] Usuarios usuario)
        {
            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();
            return CreatedAtAction(null, usuario);
        }
    }
}
