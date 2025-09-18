namespace BasketballScoreboardAPI.Models
{
    public class Juego
    {
        public int Id { get; set; }
        public string EquipoLocal { get; set; } = "Local";
        public string EquipoVisitante { get; set; } = "Visitante";
        public int PuntosLocal { get; set; }
        public int PuntosVisitante { get; set; }
        public int Cuarto { get; set; } = 1;
        public int FaltasLocal { get; set; }
        public int FaltasVisitante { get; set; }
        public TimeSpan TiempoRestante { get; set; } = TimeSpan.FromMinutes(10);
        public bool JuegoEnCurso { get; set; }
        public DateTime CreadoEn { get; set; } = DateTime.UtcNow;
        public DateTime? ActualizadoEn { get; set; }
        
        /// <summary>
        /// Navegación a los jugadores asociados a este juego.
        /// </summary>
        public ICollection<Jugador> Jugadores { get; set; } = new List<Jugador>();
    }
}