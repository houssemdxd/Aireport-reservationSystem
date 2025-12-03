using AM.Core.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AM.Core.Services
{
    public interface IPlaneService : IService<Plane>
    {
        IList<Passenger> GetPassengers(Plane plane);
        IList<Flight> GetFlights(int NbrPlane);
        bool IsAvailable(Flight flight,int NbrSeat);
        //void Add(Plane plane);

        //void Delete(Plane plane);
        //IList<Plane> GetAll();
    }
}
