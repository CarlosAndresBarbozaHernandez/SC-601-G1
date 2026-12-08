using ProductDB.DataAccess;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;

namespace ProductDB.Repositories
{
    /// <summary>
    /// Contrato genérico de acceso a datos.
    /// </summary>
    public interface IRepositoryBase<T> where T : class
    {
        IEnumerable<T> GetAll();
        IEnumerable<T> Find(Expression<Func<T, bool>> predicate);
        T GetById(object id);
        void Add(T entity);
        void Update(T entity);
        void Delete(object id);
        void Save();
    }

    /// <summary>
    /// Repositorio genérico (igual al del curso). Usa el contexto del .edmx: ProductDBEntities.
    /// El id es object porque Components usa una llave decimal.
    ///
    /// Caso Práctico 2: se agregó un segundo constructor que recibe el contexto.
    /// Así varios repositorios pueden compartir el MISMO contexto y la misma
    /// transacción (lo usa el ProductFactory).
    /// </summary>
    public class RepositoryBase<T> : IRepositoryBase<T> where T : class
    {
        protected readonly ProductDBEntities _context;
        protected readonly DbSet<T> _set;

        public RepositoryBase()
            : this(new ProductDBEntities())
        {
        }

        public RepositoryBase(ProductDBEntities context)
        {
            _context = context;
            _set = _context.Set<T>();
        }

        public IEnumerable<T> GetAll()
        {
            return _set.ToList();
        }

        public IEnumerable<T> Find(Expression<Func<T, bool>> predicate)
        {
            return _set.Where(predicate).ToList();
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
