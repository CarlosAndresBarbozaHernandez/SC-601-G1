using System;

namespace ProductDB.Models
{
    /// <summary>
    /// DTO de Componentes: es lo que viaja entre Business y la vista.
    /// La vista nunca recibe la entidad del .edmx.
    /// </summary>
    public class ComponentDto
    {
        public decimal ID { get; set; }
        public string Name { get; set; }
        public string Content { get; set; }
    }
}
