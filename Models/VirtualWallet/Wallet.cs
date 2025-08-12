using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace BookingDotCom.Models.VirtualWallet
{
	public class Wallet
	{
		[Key]
		public int walletID { get; set; }

		public string Email { get; set; }
		public string Name { get; set; }
		public string Surname { get; set; }
		public double amount { get; set; }

		public int boughtBookings { get; set; }
		public int soldBookings { get; set; }
		public int laundries { get; set; }

		public int pendingSale { get; set; }
	}

	public class Sell
	{
		[Key]
		public int sellID { get; set; }

		public string Email { get; set; }
		public string Name { get; set; }
		public string Surname { get; set; }

		public bool isBought { get; set; }

		public string reason { get; set; }
		public string RefNo { get; set; }
		public int numDays { get; set; }
		public double amount { get; set; }

		public DateTime startDate { get; set; }
		public string type { get; set; }
	}
}