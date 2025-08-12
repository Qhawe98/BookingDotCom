using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data;
using System.Linq;
using System.Web;

namespace BookingDotCom.Models.HotelDetails
{
	public class RoomType
	{
		[Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		public int typeID { get; set; }
		public int hotelId { get; set; }

		[Required]
		[DisplayName("Type")]
		[MinLength(5)]
		public string type { get; set; }

		[Required]
		[DisplayName("Total People")]
		public int peopleNo { get; set; }

		[Required]
		[DisplayName("Price")]
		public double Price { get; set; }=0.00;

		[Required]
		[DisplayName("Description")]
		[MinLength(5)]
		public string Description { get; set; }

		[Required]
		[DisplayName("Floor Number")]
		[MaxLength(2)]
		public string typeFloor { get; set; }

		[DisplayName("Image")]
		[MinLength(5)]
		public byte[] Picture { get; set; }
	}
}