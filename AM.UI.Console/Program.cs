// See https://aka.ms/new-console-template for more information
using AM.Core.Domain;
using AM.Core.Services;
using AM.Data;
//Plane p1 = new Plane();
//p1.Capacity = 50;
//p1.ManufactureDate = DateTime.Now;
//p1.MyPlaneType = PlaneType.Airbus;



//Plane p3 = new Plane() 
//{
//    MyPlaneType = PlaneType.Airbus,
//    ManufactureDate = DateTime.Now,
//    Capacity = 50
//};
//Passenger pa1, pa2, pa3;
//pa1 = new Passenger() { BirthDate = new DateTime(2000,9,27) };
//pa2 = new Staff();
//pa3 = new Traveller();

////Console.WriteLine(pa1.GetPassengerType());
////Console.WriteLine(pa2.GetPassengerType());
////Console.WriteLine(pa3.GetPassengerType());

//Console.WriteLine(pa1.Age);

//int calculatedage = -1;
//pa2.GetAge(new DateTime(2000, 4, 27),ref calculatedage);
//Console.WriteLine(calculatedage);

//Plane p2 = new Plane(PlaneType.Airbus, 100, new DateTime(2002, 2, 12));
//Flight flight = new Flight
//{Departure= "France",
//   Destination ="Italie",
//   FlightDate = new DateTime(2024,12,1),
//   EffectiveArrival = new DateTime(2024, 12, 1),
//   EstimatedDuration = 2,
//   MyPlane = p2,
//   //comment="vol sans incidents , tout s'est bien déroulé"
//};
//FullName fullname = new FullName {
//    FirstName = "saif",
//    LastName = "bouhamed",};
//Passenger passenger = new Passenger {
//    BirthDate = DateTime.Now,
//    PassportNumber = "56789",
//    EmailAddress = "saif.bouhamed@esprit.tn",
//    TelNumber = "96353942",
//    MyFullName = fullname};
//Reservation reservation = new Reservation
//{   Price = 100,
//    Seat = "R20",
//    VIP = true,
//    MyPassenger = passenger,
//    MyFlight= flight};
//var context = new AMContext();
//context.Add(reservation);
//context.SaveChanges();



//tp5Q10
//Plane plane = new Plane
//{
//    Capacity = 5,
//    ManufactureDate = DateTime.Now,
//    MyPlaneType = PlaneType.Boing,
//};
//Flight flight = new Flight
//{
//    Departure = "tunis",
//    Destination = "spain",
//    FlightDate = new DateTime(2024, 12, 1),
//    EffectiveArrival = new DateTime(2024, 12, 1),
//    EstimatedDuration = 2,
//    MyPlane = plane,
//    //comment="vol sans incidents , tout s'est bien déroulé"
//};
//var context = new AMContext();
//context.Add(flight);
//context.SaveChanges();
//var flightdb = context.Find<Flight>(flight.FlightId);
//Console.WriteLine(flightdb);
//Console.WriteLine(flightdb.MyPlane);


//tp5Q11
//var context = new AMContext();
//Flight flightdb = context.Find<Flight>(8);
//Console.WriteLine(flightdb);
//Console.WriteLine(flightdb.MyPlane);

//tp6Q6
var context = new AMContext();
var repoflight = new Repository<Flight>(context);
var repoplane = new Repository<Plane>(context);
//var PlaneService = new PlaneService(repoplane);
//var FlightService = new FlighService(repoflight);


