using System.ComponentModel.DataAnnotations;

namespace BasketballScoreboardAPI.Models
{
    public class Equipo
    {
        public int Id { get; set; }
        
        [Required(ErrorMessage = "El nombre del equipo es requerido")]
        [StringLength(50, ErrorMessage = "El nombre no puede exceder 50 caracteres")]
        public string Nombre { get; set; } = string.Empty;
        
        [StringLength(10, ErrorMessage = "La abreviatura no puede exceder 10 caracteres")]
        public string Abreviatura { get; set; } = string.Empty;
        
        [StringLength(30, ErrorMessage = "La ciudad no puede exceder 30 caracteres")]
        public string Ciudad { get; set; } = string.Empty;
        
        [StringLength(30, ErrorMessage = "El entrenador no puede exceder 30 caracteres")]
        public string Entrenador { get; set; } = string.Empty;
        
        public string ColorPrincipal { get; set; } = "#000000";
        public string ColorSecundario { get; set; } = "#FFFFFF";
        
        public DateTime CreadoEn { get; set; } = DateTime.UtcNow;
        public DateTime? ActualizadoEn { get; set; }
        
        // Relación con jugadores (para futuras expansiones)
        public ICollection<Jugador> Jugadores { get; set; } = new List<Jugador>();
    }
}