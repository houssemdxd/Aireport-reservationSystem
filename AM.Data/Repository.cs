using AM.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AM.Data
{
    public class Repository<T> : IRepository<T> where T : class
    {
        private AMContext _context;

        public Repository(AMContext _context)
        {
            this._context = _context;
        }
        public void Add(T obj)
        {
            _context.Add(obj);
        }

        public T Get(object id)
        {
            return _context.Find<T>(id);
        }

        public IList<T> GetAll()
        {
            return _context.Set<T>().ToList();
        }

        public void Remove(T obj)
        {
            _context.Remove(obj);
        }

        //public void Save()
        //{
        //   _context.SaveChanges();
        //}

        public void Update(T obj)
        {
            _context.Update(obj);
        }
    }
}
