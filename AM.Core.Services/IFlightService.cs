using AM.Core.Domain;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AM.Core.Services
{
    public interface IFlightService : IService<Flight>
    {
        IList<DateTime> GetFlightDates(string destination);
        IList<DateTime> GetFlightDates_LINQ(string destination);
        IList<Flight> GetFlights(string filterType, string filterValue);

        int GetWeeklyFlightNumber(DateTime date);
        void ShowFlightDetails(Plane plane);
        double GetDurationAverage(string destination);
        IList<Flight> SortFlights();
        IList<Passenger> GetThreeOlderTravellers(Flight flight);

        //void Add(Flight flight);
        
        //void Delete(Flight flight);
        //IList<Flight> GetAll();

    }
}
