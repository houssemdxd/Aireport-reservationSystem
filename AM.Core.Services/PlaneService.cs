using AM.Core.Domain;
using AM.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace AM.Core.Services
{
    public class PlaneService : Service<Plane>, IPlaneService
    {
        //IRepository<Plane> repo;
        //IUnitOfWork unitOfWork;
        public PlaneService(IUnitOfWork unitOfWork) : base(unitOfWork)
        {

            //this.unitOfWork = unitOfWork;
            //repo=unitOfWork.GetRepository<Plane>();
        }

        public IList<Flight> GetFlights(int NbrPlane)
        {
           return GetAll()
                .OrderByDescending(p=>p.ManufactureDate)
                .Take(NbrPlane)
                .SelectMany(p=>p.Flights)
                .OrderBy(f=>f.FlightDate)
                .ToList();
        }

        public IList<Passenger> GetPassengers(Plane plane)
        {
            return unitOfWork.GetRepository<Flight>()
                .GetAll()
                .Where(f=>f.PlaneId == plane.PlaneId)
                .SelectMany(f=>f.Reservations)
                .Select(r=>r.MyPassenger)
                .Distinct()
                .ToList();
        }

        public bool IsAvailable(Flight flight, int NbrSeat)
        {
           int placeReserve = flight.Reservations.Count;
            return (flight.MyPlane.Capacity - placeReserve) >= NbrSeat; 
        }
        //public void Add(Plane plane){
        //    repo.Add(plane);
        //    unitOfWork.save();
        //    //repo.Save();
        //    //
        //    }
        //public void Delete(Plane plane)
        //{
        //    repo.Remove(plane);
        //    unitOfWork.save();
        //    //repo.Save();
        //}

        //public IList<Plane> GetAll()
        //{
        //    return repo.GetAll();
        //}

    }
}
