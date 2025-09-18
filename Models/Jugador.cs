namespace BasketballScoreboardAPI.Models
{
    public class Jugador
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Equipo { get; set; } = string.Empty;
        public int Numero { get; set; }
        public int Faltas { get; set; }
        public int Puntos { get; set; }
        public int JuegoId { get; set; }  // ← Este debe coincidir con el HasForeignKey
        public Juego? Juego { get; set; }
    }
}