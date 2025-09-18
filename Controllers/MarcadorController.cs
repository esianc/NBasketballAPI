using BasketballScoreboardAPI.Data;
using BasketballScoreboardAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BasketballScoreboardAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MarcadorController : ControllerBase
    {
        private readonly AppDbContext _contexto;

        public MarcadorController(AppDbContext contexto)
        {
            _contexto = contexto;
        }

        // GET: api/marcador/actual
        /// <summary>
        /// Obtiene el juego actual. Si no existe, crea uno nuevo
        /// </summary>
        /// <returns>JuegoId</returns>
        [HttpGet("actual")]
        public async Task<ActionResult<Juego>> ObtenerJuegoActual()
        {
            var juego = await _contexto.Juegos
                .Include(j => j.Jugadores)
                .OrderByDescending(j => j.CreadoEn)
                .FirstOrDefaultAsync();

            if (juego == null)
            {
                juego = new Juego();
                _contexto.Juegos.Add(juego);
                await _contexto.SaveChangesAsync();
            }

            return Ok(juego);
        }

        // POST: api/marcador/nuevo
        /// <summary>
        /// Crea un nuevo juego
        /// </summary>
        /// <returns>JuegoId</returns>
        [HttpPost("nuevo")]
        public async Task<ActionResult<Juego>> CrearNuevoJuego()
        {
            var juego = new Juego();
            _contexto.Juegos.Add(juego);
            await _contexto.SaveChangesAsync();

            return CreatedAtAction(nameof(ObtenerJuegoActual), new { id = juego.Id }, juego);
        }

        // PUT: api/marcador/actualizar-puntos
        /// <summary>
        /// Actualiza los puntos de un equipo
        /// </summary>
        /// <param name="solicitud"></param>
        /// <returns>JuegoId</returns>
        [HttpPut("actualizar-puntos")]
        public async Task<ActionResult<Juego>> ActualizarPuntos([FromBody] ActualizarPuntosRequest solicitud)
        {
            var juego = await _contexto.Juegos.FindAsync(solicitud.JuegoId);
            if (juego == null) return NotFound();

            if (solicitud.Equipo == "local")
            {
                juego.PuntosLocal += solicitud.Puntos;
                if (juego.PuntosLocal < 0) juego.PuntosLocal = 0;
            }
            else if (solicitud.Equipo == "visitante")
            {
                juego.PuntosVisitante += solicitud.Puntos;
                if (juego.PuntosVisitante < 0) juego.PuntosVisitante = 0;
            }

            juego.ActualizadoEn = DateTime.UtcNow;
            await _contexto.SaveChangesAsync();

            return Ok(juego);
        }

        // PUT: api/marcador/actualizar-faltas
        /// <summary>
        /// Actualiza las faltas de un equipo
        /// </summary>
        /// <param name="solicitud"></param>
        /// <returns>JuegoId</returns>
        [HttpPut("actualizar-faltas")]
        public async Task<ActionResult<Juego>> ActualizarFaltas([FromBody] ActualizarFaltasRequest solicitud)
        {
            var juego = await _contexto.Juegos.FindAsync(solicitud.JuegoId);
            if (juego == null) return NotFound();

            if (solicitud.Equipo == "local")
            {
                juego.FaltasLocal += solicitud.Cambio;
                if (juego.FaltasLocal < 0) juego.FaltasLocal = 0;
            }
            else if (solicitud.Equipo == "visitante")
            {
                juego.FaltasVisitante += solicitud.Cambio;
                if (juego.FaltasVisitante < 0) juego.FaltasVisitante = 0;
            }

            juego.ActualizadoEn = DateTime.UtcNow;
            await _contexto.SaveChangesAsync();

            return Ok(juego);
        }

        // PUT: api/marcador/actualizar-cuarto
        /// <summary>
        /// Actualiza el cuarto actual del juego
        /// </summary>
        /// <param name="solicitud"></param>
        /// <returns>JuegoId</returns>
        [HttpPut("actualizar-cuarto")]
        public async Task<ActionResult<Juego>> ActualizarCuarto([FromBody] ActualizarCuartoRequest solicitud)
        {
            var juego = await _contexto.Juegos.FindAsync(solicitud.JuegoId);
            if (juego == null) return NotFound();

            juego.Cuarto = solicitud.Cuarto;
            juego.ActualizadoEn = DateTime.UtcNow;
            await _contexto.SaveChangesAsync();

            return Ok(juego);
        }

        // PUT: api/marcador/actualizar-tiempo
        /// <summary>
        /// Actualiza el tiempo restante y el estado del juego (en curso o no)
        /// </summary>
        /// <param name="solicitud"></param>
        /// <returns>JuegoId</returns>
        [HttpPut("actualizar-tiempo")]
        public async Task<ActionResult<Juego>> ActualizarTiempo([FromBody] ActualizarTiempoRequest solicitud)
        {
            var juego = await _contexto.Juegos.FindAsync(solicitud.JuegoId);
            if (juego == null) return NotFound();

            juego.TiempoRestante = solicitud.TiempoRestante;
            juego.JuegoEnCurso = solicitud.JuegoEnCurso;
            juego.ActualizadoEn = DateTime.UtcNow;
            await _contexto.SaveChangesAsync();

            return Ok(juego);
        }

        // PUT: api/marcador/reiniciar
        /// <summary>
        /// Reinicia el juego a su estado inicial
        /// </summary>
        /// <param name="juegoId"></param>
        /// <returns>IdJuego</returns>
        [HttpPut("reiniciar")]
        public async Task<ActionResult<Juego>> ReiniciarJuego([FromBody] int juegoId)
        {
            var juego = await _contexto.Juegos.FindAsync(juegoId);
            if (juego == null) return NotFound();

            juego.PuntosLocal = 0;
            juego.PuntosVisitante = 0;
            juego.FaltasLocal = 0;
            juego.FaltasVisitante = 0;
            juego.Cuarto = 1;
            juego.TiempoRestante = TimeSpan.FromMinutes(10);
            juego.JuegoEnCurso = false;
            juego.ActualizadoEn = DateTime.UtcNow;

            await _contexto.SaveChangesAsync();

            return Ok(juego);
        }

        // PUT: api/marcador/actualizar-equipos
        /// <summary>
        /// Actualiza los nombres de los equipos
        /// </summary>
        /// <param name="solicitud"></param>
        /// <returns>JuegoId</returns>
        [HttpPut("actualizar-equipos")]
        public async Task<ActionResult<Juego>> ActualizarNombresEquipos([FromBody] ActualizarEquiposRequest solicitud)
        {
            var juego = await _contexto.Juegos.FindAsync(solicitud.JuegoId);
            if (juego == null) return NotFound();

            juego.EquipoLocal = solicitud.EquipoLocal;
            juego.EquipoVisitante = solicitud.EquipoVisitante;
            juego.ActualizadoEn = DateTime.UtcNow;

            await _contexto.SaveChangesAsync();

            return Ok(juego);
        }
    }

    // DTOs
    /// <summary>
    /// Request para actualizar puntos
    /// </summary>
    public class ActualizarPuntosRequest
    {
        public int JuegoId { get; set; }
        public string Equipo { get; set; } = string.Empty;
        public int Puntos { get; set; }
    }
    
    /// <summary>
    /// Request para actualizar faltas
    /// </summary>
    public class ActualizarFaltasRequest
    {
        public int JuegoId { get; set; }
        public string Equipo { get; set; } = string.Empty;
        public int Cambio { get; set; }
    }
    /// <summary>
    /// Request para actualizar el cuarto del juego
    /// </summary>
    public class ActualizarCuartoRequest
    {
        public int JuegoId { get; set; }
        public int Cuarto { get; set; }
    }

    /// <summary>
    /// Request para actualizar el tiempo restante y el estado del juego 
    /// </summary>
    public class ActualizarTiempoRequest
    {
        public int JuegoId { get; set; }
        public TimeSpan TiempoRestante { get; set; }
        public bool JuegoEnCurso { get; set; }
    }

    /// <summary>
    /// Request para actualizar los nombres de los equipos 
    /// </summary>
    public class ActualizarEquiposRequest
    {
        public int JuegoId { get; set; }
        public string EquipoLocal { get; set; } = string.Empty;
        public string EquipoVisitante { get; set; } = string.Empty;
    }
}