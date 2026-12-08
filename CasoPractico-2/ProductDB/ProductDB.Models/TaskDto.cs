using System;

namespace ProductDB.Models
{
    /// <summary>
    /// DTO de una tarea (tabla dbo.Tasks) para la pantalla de Background Tasks.
    /// </summary>
    public class TaskDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Status { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? LastModified { get; set; }

        /// <summary>Correo del usuario que creó la tarea (columna ModifiedBy).</summary>
        public string CreatedBy { get; set; }

        /// <summary>true si es una tarea de creación de producto (tiene parámetros válidos).</summary>
        public bool IsBackgroundTask { get; set; }

        /// <summary>Parámetros del producto (null en las tareas viejas del script).</summary>
        public ProductTaskParameters Parameters { get; set; }

        /// <summary>Texto de la tarea cuando no es Background Task (tareas viejas).</summary>
        public string Description { get; set; }

        /// <summary>Mensaje de error tomado de Notifications (solo si Status = error).</summary>
        public string ErrorMessage { get; set; }

        /// <summary>Lugar en la fila FIFO (1 = la siguiente en procesarse). Solo para tareas "new".</summary>
        public int? QueuePosition { get; set; }
    }
}
