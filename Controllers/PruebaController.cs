using BasketballScoreboardAPI.Data;
using BasketballScoreboardAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BasketballScoreboardAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PruebaController : ControllerBase
    {
        private readonly AppDbContext _contexto;

        public PruebaController(AppDbContext contexto)
        {
            _contexto = contexto;
        }

        [HttpGet("probar-bd")]
        public async Task<ActionResult> ProbarBaseDeDatos()
        {
            try
            {
                // Crear un juego de prueba
                var juegoPrueba = new Juego
                {
                    EquipoLocal = "Lakers",
                    EquipoVisitante = "Warriors",
                    PuntosLocal = 0,
                    PuntosVisitante = 0,
                    Cuarto = 1,
                    TiempoRestante = TimeSpan.FromMinutes(10)
                };

                _contexto.Juegos.Add(juegoPrueba);
                await _contexto.SaveChangesAsync();

                // Verificar que se guardó correctamente
                var juegoGuardado = await _contexto.Juegos.FirstOrDefaultAsync();
                
                return Ok(new {
                    mensaje = "Base de datos funcionando correctamente",
                    juego = juegoGuardado
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new {
                    mensaje = "Error en la base de datos",
                    error = ex.Message
                });
            }
        }

        [HttpGet("todos-juegos")]
        public async Task<ActionResult<IEnumerable<Juego>>> ObtenerTodosLosJuegos()
        {
            var juegos = await _contexto.Juegos.ToListAsync();
            return Ok(juegos);
        }

        [HttpGet("juego/{id}")]
        public async Task<ActionResult<Juego>> ObtenerJuegoPorId(int id)
        {
            var juego = await _contexto.Juegos.FindAsync(id);
            if (juego == null) return NotFound();
            return Ok(juego);
        }
    }
}