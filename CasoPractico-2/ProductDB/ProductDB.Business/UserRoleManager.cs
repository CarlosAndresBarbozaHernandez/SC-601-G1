using ProductDB.Models;
using ProductDB.Repositories;
using System.Collections.Generic;
using System.Linq;

namespace ProductDB.Business
{
    /// <summary>Usuarios por rol: solo consulta (la tabla no tiene llave primaria).</summary>
    public class UserRoleManager
    {
        private readonly UserRoleRepository _repository;

        public UserRoleManager()
        {
            _repository = new UserRoleRepository();
        }

        public IEnumerable<UserRoleDto> GetAll()
        {
            return _repository.GetAll().Select(x => new UserRoleDto
            {
                Id = x.Id,
                RoleID = x.RoldID,
                UserID = x.UserID
            }).ToList();
        }
    }
}
