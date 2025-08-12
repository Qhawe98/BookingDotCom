using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace BookingDotCom.Models.HotelDetails
{
	public class Hotel
	{
		[Key]
		public int hotelID { get; set; }

		[Required]
		[DisplayName("Name")]
		[MinLength(5)]
		public string Name { get; set; }

		[Required]
		[DisplayName("Contact No")]
		[MinLength(10)]
		public string ContactNo { get; set; }

		[Required]
		[DisplayName("Address")]
		[MinLength(6)]
		public string Address { get; set; }

		[Required]
		[DisplayName("City")]
		public string City { get; set; }


		[DisplayName("Hotel Image")]
		public byte[] hotelImage { get; set; }
	}
}