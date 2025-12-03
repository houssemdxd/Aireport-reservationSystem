using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AM.Core.Services
{
    public interface IService<T> where T : class
    {
        void Add(T obj);
        T Get(object id);
        IList<T> GetAll();
        void Delete(T obj);
        void Update(T obj);
    }
}
