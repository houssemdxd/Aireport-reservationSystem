using AM.Core.Domain;
using AM.Core.Interfaces;

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AM.Core.Services
{
    public class FlighService : Service<Flight>,IFlightService
    {
        public IList<Flight> Flights{ get; set; }

        //IRepository<Flight> repo;
        //IUnitOfWork unitOfWork;

        public FlighService(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            Flights = GetAll();
            //this.unitOfWork = unitOfWork;
            //repo= unitOfWork.GetRepository<Flight>();
        }

        //public void Add(Flight flight)
        //{
        //   repo.Add(flight);
        //    unitOfWork.save();
        //   //repo.Save();
        //}

        //public IList<Flight> GetAll()
        //{
        //   return repo.GetAll();
        //}

        public double GetDurationAverage(string destination)
        {
            return Flights
                .Where(f => f.Destination == destination)
                .Average(f => f.EstimatedDuration);
        }

        public IList<DateTime> GetFlightDates(string destination)
        {
            IList<DateTime> result = new List<DateTime>();
            foreach (var flight in Flights) {
                if(flight.Destination == destination)
                    result.Add(flight.FlightDate);
            }
            return result;
        }
        public IList<DateTime> GetFlightDates_LINQ(string destination)
        {
            //// FCT avancée de LINQ
            //return Flights
            //    .Where(f => f.Destination == destination)
            //    .Select(f => f.FlightDate)
            //    .ToList();
            // LINQ intégré
            return (from flight in Flights
                   where flight.Destination == destination
                   select flight.FlightDate).ToList();
                
        }

        public IList<Flight> GetFlights(string filterType, string filterValue)
        {
            IList<Flight> result = new List<Flight>();
            switch(filterType){

                case "FlightId":
                    foreach (var f in Flights)
                    {
                            if (f.FlightId.ToString() == filterValue)
                            //if (f.FlightId == int.Parse(filterValue))
                            result.Add(f);
                    }
                    break;
                case "Destination":
                    foreach (var f in Flights)
                    {
                        if (f.Destination == filterValue)
                            result.Add(f);
                    }
                    break;
                case "Departure":
                    foreach (var f in Flights)
                    {
                        if (f.Departure == filterValue)
                            result.Add(f);
                    }
                    break;
                case "FlightDate":
                    foreach (var f in Flights)
                    {
                        if (f.FlightDate.ToString() == filterValue)
                            result.Add(f);
                    }
                    break;
                case "EffectiveArrival":
                    foreach (var f in Flights)
                    {
                        if (f.EffectiveArrival.ToString() == filterValue)
                            result.Add(f);
                    }
                    break;
                case "EstimatedDuration":
                    foreach (var f in Flights)
                    {
                        if (f.EstimatedDuration.ToString() == filterValue)
                            result.Add(f);
                    }
                    break;
            }
            return result;
        }

        public IList<Passenger> GetThreeOlderTravellers(Flight flight)
        {
            //return flight
            //    .Passengers
            //    .OrderByDescending(p => p.Age)
            //    .Take(3)
            //    .ToList();
            return null;
        }

        public int GetWeeklyFlightNumber(DateTime date)
        {
            DateTime datefinale = date.AddDays(7);
            //return Flights
            //    .Where(f => f.FlightDate >= date && f.FlightDate < datefinale)
            //    .Count();
            return (from f in Flights
                    where f.FlightDate >= date && f.FlightDate < datefinale
                    select f).Count();
        }

        //public void Delete(Flight flight)
        //{
        //    repo.Remove(flight);
        //    unitOfWork.save();
        //    //repo.Save();
        //}

        public void ShowFlightDetails(Plane plane)
        {
            var flights = Flights
                .Where(f => f.MyPlane.PlaneId == plane.PlaneId)
                .Select(f => new { f.FlightDate, f.Destination });
            foreach (var f in flights)
            {
                Console.WriteLine("FlightDate:"+f.FlightDate.ToString()
                                 +";Destination:"+f.Destination);
            }
        }
        public IList<Flight> SortFlights()
        {
            return Flights.OrderByDescending(f => f.EstimatedDuration)
                .ToList();
        }


    }
}
