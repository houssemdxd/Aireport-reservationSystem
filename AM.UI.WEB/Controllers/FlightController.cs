using AM.Core.Domain;
using AM.Core.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AM.UI.WEB.Controllers
{
    public class FlightController : Controller
    {
        readonly IFlightService flightService;
        readonly IPlaneService planeService;
        public FlightController(IFlightService flightService, IPlaneService planeService)
        {
            this.flightService = flightService;
            this.planeService = planeService;
        }
        // GET: FlightController
        public ActionResult Index(string filter,bool? sort)
        {
            if(sort == true)
            {
                return View(flightService.SortFlights());
            }
            DateTime date;
            if (String.IsNullOrEmpty(filter))
            {
                return View(flightService.GetAll());
            }
            else if(DateTime.TryParse(filter,out date))
            {
                return View(flightService
                    .GetAll()
                    .Where(f=>f.FlightDate == date));
            }

            return View(flightService.GetAll());
        }

        // GET: FlightController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: FlightController/Create
        public ActionResult Create()
        {
            var planes = planeService.GetAll();
            ViewBag.Planes = new SelectList(planes, "PlaneId", "PlaneId");
            return View();
        }

        // POST: FlightController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Flight flight, IFormFile file/*IFormCollection collection*/)
        {
            try
            {
                    if (file != null)
                    {
                        flight.Destination = file.FileName;
                        var path = Path.Combine(Directory.GetCurrentDirectory(),
                       "wwwroot", "uploads", file.FileName);
                        using (System.IO.Stream stream = new FileStream(path,
                       FileMode.Create))
                        {
                            file.CopyTo(stream);
                        }
                    }
                    flightService.Add(flight);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: FlightController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: FlightController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: FlightController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: FlightController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
