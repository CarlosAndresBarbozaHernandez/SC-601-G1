namespace ProductDB.Models
{
    /// <summary>Resultado del botón "Resetear": cuántas filas se borraron de cada tabla.</summary>
    public class DemoResetResultDto
    {
        public int Products { get; set; }
        public int Inventories { get; set; }
        public int Categories { get; set; }
        public int Tasks { get; set; }
    }
}
