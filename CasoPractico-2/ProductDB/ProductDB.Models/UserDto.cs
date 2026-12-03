using System;

namespace ProductDB.Models
{
    /// <summary>
    /// DTO de Usuarios: es lo que viaja entre Business y la vista.
    /// La vista nunca recibe la entidad del .edmx.
    /// </summary>
    public class UserDto
    {
        public int UserID { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public int? RoleID { get; set; }
        public string RoleName { get; set; }
        public bool IsActive { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? LastModified { get; set; }
        public string ModifiedBy { get; set; }
        public string Password { get; set; }   // solo de entrada: el Manager guarda el hash
    }
}
