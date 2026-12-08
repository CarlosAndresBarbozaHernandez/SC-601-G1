using System.Collections.Generic;

namespace ProductDB.Models
{
    /// <summary>
    /// Una página de la pantalla de Notificaciones:
    /// las notificaciones a mostrar y los datos del filtro y la paginación.
    /// </summary>
    public class NotificationPageDto
    {
        public NotificationPageDto()
        {
            Items = new List<NotificationDto>();
        }

        public List<NotificationDto> Items { get; set; }

        /// <summary>true = solo errores de tareas; false = todas.</summary>
        public bool OnlyTaskErrors { get; set; }

        public int Page { get; set; }
        public int TotalPages { get; set; }

        /// <summary>Cantidad de errores de tareas (para la pestaña).</summary>
        public int TaskErrorCount { get; set; }

        /// <summary>Cantidad total de notificaciones (para la pestaña).</summary>
        public int TotalCount { get; set; }
    }
}
