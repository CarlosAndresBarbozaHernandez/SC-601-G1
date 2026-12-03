using System;

namespace ProductDB.Models
{
    /// <summary>
    /// DTO de Usuarios por rol: es lo que viaja entre Business y la vista.
    /// La vista nunca recibe la entidad del .edmx.
    /// </summary>
    public class UserRoleDto
    {
        public decimal? Id { get; set; }
        public decimal? RoleID { get; set; }
        public decimal? UserID { get; set; }
    }
}
