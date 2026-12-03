using System;

namespace ProductDB.Models
{
    /// <summary>
    /// DTO de Acciones de usuario: es lo que viaja entre Business y la vista.
    /// La vista nunca recibe la entidad del .edmx.
    /// </summary>
    public class UserActionDto
    {
        public decimal? Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
    }
}
