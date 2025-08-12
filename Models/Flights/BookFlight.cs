using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace BookingDotCom.Models.Flights
{
    public class BookFlight
    {
        public int Id { get; set; } 
        public string PassengerName { get; set; }
        public string PassengerSurname { get; set; }
        public string PassengerEmail { get; set; }
        public int routeID { get; set; }
        public string DepartureDate { get; set; }
        public int NumberOfPassengers { get; set; }
        public decimal TotalPrice { get; set; }
        public string BookingReference { get; set; }
        public bool IsConfirmed { get; set; }
    }


    public class Airline
    {
        public int Id { get; set; } 
        public string Name { get; set; }

        [StringLength(3, MinimumLength = 3)]
        public string Code { get; set; }
        public string City { get; set; } 
        public string Country { get; set; }
        public string TimeZone { get; set; }
        public byte[] Picture { get; set; }
        public double PriceFirstClass { get; set; }
        public double PriceEconomy { get; set; }
        public bool IsInternational { get; set; }
    }


    public class Airport
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string City { get; set; }
        public string Country { get; set; }
    }


    public class Flight
	{
        public int Id { get; set; }
        public int AirlineId { get; set; }
        public int AirportId { get; set; }
		public double PricePerSeat { get; set; }
		public string Name { get; set; }
		public string Email { get; set; }
		public string seat { get; set; }
		public string time { get; set; }
		public string date { get; set; }
		public string departure { get; set; }
		public string destination { get; set; }
		public bool isPaid { get; set; }
		public string Code { get; set; }
		public byte[] Barcode { get; set; }
		public bool isBoarded { get; set; }
	}

}