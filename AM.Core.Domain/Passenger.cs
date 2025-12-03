using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace AM.Core.Domain
{
    public class Passenger 
    {
        
        // public int PassengerId { get; set; }

        [DataType(DataType.Date, ErrorMessage = "BirthDate need to be a datime type ")]
        [Display(Name = "Date of Birth")]
        public DateTime BirthDate { get; set; }
        [Key]
        [StringLength(7, MinimumLength = 7, ErrorMessage = "Passport number must be 7 characters long.")]
        public string PassportNumber { get; set; }
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        public string EmailAddress { get; set; }
        //[StringLength(25, MinimumLength = 3, ErrorMessage = "First name must be between 3 and 25 characters.")]
        //public string FirstName { get; set; }
        //public string LastName { get; set; }
        public FullName MyFullName { get; set; }
        [Phone(ErrorMessage = "Invalid phone number")]
        public string TelNumber { get; set; }
        public int Age { get
            {
                int age= DateTime.Now.Year - BirthDate.Year;
                if ((DateTime.Now.Month < BirthDate.Month) ||
                    (DateTime.Now.Month == BirthDate.Month && DateTime.Now.Day < BirthDate.Day))
                    age--;
                return age;
            }}
        // public IList <Flight> Flights { get; set; }
        public virtual IList<Reservation> Reservations { get; set; }
        public override string ToString()
        {
            return 
                "BirthDate: " + BirthDate + 
                "PassportNumber: " + PassportNumber + 
                "EmailAddress: " + EmailAddress + 
                "FirstName: " + MyFullName.FirstName+ 
                "LastName: " + MyFullName.LastName + 
                "TelNumber: " + TelNumber;
        }
        //public bool CheckProfile(string firstName, string lastName)
        //{
        //    return firstName == FirstName && lastName == LastName;
        //}
        //public bool CheckProfile(string firstName, string lastName,string email)
        //{
        //    return firstName == FirstName && lastName == LastName && email == EmailAddress;
        //}
        public bool CheckProfile(string firstName, string lastName, string email=null)
        {
            if(email !=null)
            return firstName == MyFullName.FirstName && lastName == MyFullName.LastName && email == EmailAddress;
            else
                return firstName == MyFullName.FirstName && lastName == MyFullName.LastName;

        }
        public virtual string GetPassengerType()
        {
            return "I'm a passenger";
        }
        public void GetAge(DateTime birthDate,ref int calculatedAge) 
        {
            calculatedAge =  DateTime.Now.Year - birthDate.Year;
            if ((DateTime.Now.Month < birthDate.Month) || 
                (DateTime.Now.Month == birthDate.Month && DateTime.Now.Day < birthDate.Day))
                calculatedAge--;
           
        }
        //public void GetAge(Passenger pa)
        //{
        //    pa.Age = DateTime.Now.Year - pa.BirthDate.Year;
        //    if ((DateTime.Now.Month < pa.BirthDate.Month) ||
        //        (DateTime.Now.Month == pa.BirthDate.Month && DateTime.Now.Day < pa.BirthDate.Day))
        //        pa.Age--;
            
        //}
    }
}
