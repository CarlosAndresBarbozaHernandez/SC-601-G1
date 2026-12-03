using System;

namespace ProductDB.Models
{
    /// <summary>
    /// DTO de Roles: es lo que viaja entre Business y la vista.
    /// La vista nunca recibe la entidad del .edmx.
    /// </summary>
    public class RoleDto
    {
        public int RoleID { get; set; }
        public string RoleName { get; set; }
    }
}
