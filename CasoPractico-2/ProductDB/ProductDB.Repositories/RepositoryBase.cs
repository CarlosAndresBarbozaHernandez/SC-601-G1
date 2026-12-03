using ProductDB.DataAccess;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace ProductDB.Repositories
{
    /// <summary>
    /// Contrato genérico de acceso a datos.
    /// </summary>
    public interface IRepositoryBase<T> where T : class
    {
        IEnumerable<T> GetAll();
        T GetById(object id);
        void Add(T entity);
        void Update(T entity);
        void Delete(object id);
        void Save();
    }

    /// <summary>
    /// Repositorio genérico (igual al del curso). Usa el contexto del .edmx: ProductDBEntities.
    /// El id es object porque Components usa una llave decimal.
    /// </summary>
    public class RepositoryBase<T> : IRepositoryBase<T> where T : class
    {
        protected readonly ProductDBEntities _context;
        protected readonly DbSet<T> _set;

        public RepositoryBase()
        {
            _context = new ProductDBEntities();
            _set = _context.Set<T>();
        }

        public IEnumerable<T> GetAll()
        {
            return _set.ToList();
        }

        public T GetById(object id)
        {
            return _set.Find(id);
        }

        public void Add(T entity)
        {
            _set.Add(entity);
            Save();
        }

        public void Update(T entity)
        {
            if (_context.Entry(entity).State == EntityState.Detached)
                _set.Attach(entity);

            _context.Entry(entity).State = EntityState.Modified;
            Save();
        }

        public void Delete(object id)
        {
            T entityToDelete = _set.Find(id);
            if (entityToDelete != null)
            {
                _set.Remove(entityToDelete);
                Save();
            }
        }

        public void Save()
        {
            _context.SaveChanges();
        }
    }
}
