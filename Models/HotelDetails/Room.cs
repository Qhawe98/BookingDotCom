using BookingDotCom.Models.HotelDetails;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace BookingDotCom.Models.HotelDetails
{
	public class Room
	{
		[Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		public int roomID { get; set; }

		[DisplayName("Hotel ID")]
		public int hotelId { get; set; }
		public int typeId { get; set; }

		[DisplayName("Room Type")]
		public string type { get; set; }

		[DisplayName("Room Number")]
		public string RoomNo { get; set; }

		[DisplayName("Room Key")]
		public string RoomKey { get; set; }

		[DisplayName("Room Floor")]
		public string RoomFloor { get; set; }


		[DisplayName("Room status")]
		public string status { get; set; }
	}
}