using ProductDB.Models;
using ProductDB.Repositories;
using System.Collections.Generic;
using System.Linq;

namespace ProductDB.Business
{
    /// <summary>Acciones de usuario: solo consulta (la tabla no tiene llave primaria).</summary>
    public class UserActionManager
    {
        private readonly UserActionRepository _repository;

        public UserActionManager()
        {
            _repository = new UserActionRepository();
        }

        public IEnumerable<UserActionDto> GetAll()
        {
            return _repository.GetAll().Select(x => new UserActionDto
            {
                Id = x.Id,
                Name = x.Name,
                Description = x.Description
            }).ToList();
        }
    }
}
