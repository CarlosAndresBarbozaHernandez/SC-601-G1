namespace Mapiticos.Models.ViewModels
{
    // Un lugar de Costa Rica que vino del buscador externo; no está en nuestra base
    public class LugarExternoViewModel
    {
        public string Nombre { get; set; } = "";
        public string Detalle { get; set; } = "";   // cantón, provincia...
        public decimal Latitud { get; set; }
        public decimal Longitud { get; set; }
    }
}
