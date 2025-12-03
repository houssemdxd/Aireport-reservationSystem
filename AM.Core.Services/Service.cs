using AM.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AM.Core.Services
{
    public class Service<T> : IService<T> where T : class
    {
        IRepository<T> repo;
        protected IUnitOfWork unitOfWork;
        public Service(IUnitOfWork unitOfWork) 
        {
            this.unitOfWork = unitOfWork;
            repo = unitOfWork.GetRepository<T>();
        }
        public void Add(T obj)
        {
            repo.Add(obj);
            unitOfWork.save();
        }
        public void Delete(T obj)
        {
            repo.Remove(obj);
            unitOfWork.save();
        }
        public T Get(object id)
        {
            return repo.Get(id);
        }
        public IList<T> GetAll()
        {
            return repo.GetAll();
        }
        public void Update(T obj)
        {
            repo.Update(obj);
            unitOfWork.save();
        }
    }
}
