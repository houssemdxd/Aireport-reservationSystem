using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AM.Core.Interfaces
{
    public interface IRepository<T> where T : class
    {
        void Add(T obj);
        T Get(object id);
        IList<T> GetAll();
        void Remove(T obj);
        void Update(T obj);
        //void Save();
    }
}
