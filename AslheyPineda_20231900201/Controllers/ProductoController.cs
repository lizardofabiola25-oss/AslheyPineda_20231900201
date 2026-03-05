using AslheyPineda_20231900201.Models;
using AslheyPineda_20231900201.Services;
using Microsoft.AspNetCore.Mvc;

namespace AslheyPineda_20231900201.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductoController : ControllerBase
    {
        private readonly ProductoAppService _appService;

        public ProductoController(ProductoAppService appService)
        {
            _appService = appService;
        }

        [HttpGet]
        public IActionResult GetTodos() =>
            Ok(_appService.ObtenerTodos());

        [HttpGet("{id}")]
        public IActionResult GetPorId(int id)
        {
            var producto = _appService.ObtenerPorId(id);
            if (producto == null) return NotFound();
            return Ok(producto);
        }

        [HttpPost]
        public IActionResult Post([FromBody] Producto producto) =>
            Ok(_appService.Agregar(producto));

        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] Producto producto) =>
            Ok(_appService.Actualizar(id, producto));

        [HttpDelete("{id}")]
        public IActionResult Delete(int id) =>
            Ok(_appService.Eliminar(id));
    }
}