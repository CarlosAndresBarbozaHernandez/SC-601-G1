using Mapiticos.Models.ViewModels;

namespace Mapiticos.Servicios
{
    public interface IBuscadorLugares
    {
        // Se enciende y apaga en appsettings.json, sin recompilar
        bool Activo { get; }

        // null = el servicio está apagado, ocupado o no respondió. Lista vacía = no hay resultados
        Task<List<LugarExternoViewModel>?> BuscarAsync(string texto, CancellationToken cancelacion);
    }
}
