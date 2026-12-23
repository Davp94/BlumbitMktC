using BlumbitMktC.Dto;
using BlumbitMktC.Services;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BlumbitMktC.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ComprasController(
        IComprasService comprasService,
        IValidator<CreateCompraDto> createCompraValidator) : ControllerBase
    {
        private readonly IComprasService _compraService = comprasService;
        private readonly IValidator<CreateCompraDto> _createCompraValidator = createCompraValidator;

        [HttpGet]
        [Authorize]
        public async Task<ActionResult<IEnumerable<CompraResponseDto>>> FindAllCompras() =>
            Ok(await _compraService.FindAllCompras());

        [HttpGet("{id:int}")]
        [Authorize]
        public async Task<ActionResult<CompraResponseDto>> FindCompraById(int id) =>
            Ok(await _compraService.FindCompraById(id));

        [HttpPost]
        [Authorize(Roles = "ADMIN")]
        public async Task<ActionResult<CompraResponseDto>> CreateCompra([FromBody] CreateCompraDto dto)
        {
            var validationResult = await _createCompraValidator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                foreach (var error in validationResult.Errors)
                {
                    ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
                }

                return ValidationProblem(ModelState);
            }

            var created = await _compraService.CreateCompra(dto);
            return CreatedAtAction(nameof(FindCompraById), new { id = created.Id }, created);
        }

        [HttpPost("{id:int}/anular")]
        [Authorize(Roles = "ADMIN")]
        public async Task<IActionResult> AnularCompra(int id)
        {
            await _compraService.AnularCompra(id);
            return NoContent();
        }

        [HttpGet("{id:int}/report")]
        [Authorize]
        public async Task<ActionResult> GenerateComprasReport(int id)
        {
            var reportCompra = await _compraService.GenerateComprasReportPdf(id);
            return File(reportCompra, "application/pdf", $"compra_{id}_report.pdf");
        }
    }
}
