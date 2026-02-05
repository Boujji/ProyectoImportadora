using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ImportadoraApi.Models;
using Microsoft.AspNetCore.Authorization;
using ImportadoraApi.Servicios;

namespace ImportadoraApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReportesController : ControllerBase
    {
        private readonly BibliotecaApiServices _bibliotecaApiServices;

        public ReportesController(BibliotecaApiServices bibliotecaApiServices)
        {
            _bibliotecaApiServices = bibliotecaApiServices;
        }

        [HttpGet]
        public async Task<ActionResult> GetLibros()
        {
            var libros = await _bibliotecaApiServices.GetLibros();
            return Ok(libros);
        }
    }
}