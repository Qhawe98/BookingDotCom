using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace BookingDotCom.Models.Reservations
{
	public class Booking
	{
		[Key]
		public string BookingID { get; set; }
		public int typeID { get; set; }

		[DisplayName("RefNo")]
		public string RefNo { get; set; }

		[DisplayName("Guest Name")]
		public string name { get; set; }

		[DisplayName("Guest Surname")]
		public string surname { get; set; }

		[DisplayName("Guest Email")]
		public string email { get; set; }

		[DisplayName("Type")]
		[MinLength(5)]
		public string type { get; set; }

		[DisplayName("Price")]
		public double Price { get; set; } = 0.00;

		[DisplayName("Picture")]
		public byte[] Picture { get; set; }

		[DisplayName("Total Cost")]
		public double total { get; set; } = 0.00;

		[DisplayName("Total Cost")]
		public double totalcost { get; set; } = 0.00;

		[DisplayName("Deposit")]
		public double deposit { get; set; } = 0.00;
		
		[DisplayName("Booking total")]
		public double bookingtotal { get; set; } = 0.00;

		[DisplayName("Tax")]
		public double tax { get; set; } = 0.00;

		[DisplayName("Check In")]
		[DataType(DataType.Date)]
		public DateTime CheckInDate { get; set; }

		[DisplayName("Check Out")]
		[DataType(DataType.Date)]
		public DateTime CheckOutDate { get; set; }
		public string CheckOutD { get; set; }

		public string check_InDate { get; set; }
		public bool CheckedIn { get; set; }

		public string check_OutDate { get; set; }
		public bool CheckedOut { get; set; }

		[DisplayName("Days Reserved")]
		public int days { get; set; }

		[DisplayName("Status")]
		public string status { get; set; }

		[DisplayName("Status")]
		public string CheckIntatus { get; set; }



		public string CheckinRefNo { get; set; }
		public string DepositDate { get; set; }

		[DisplayName("Status")]
		
		public bool depositState { get; set; }
		public bool paymentState { get; set; }

		public int RoomID { get; set; }
		public string Room { get; set; }
		public string RoomKey { get; set; }
		public string RoomFloor { get; set; }
		public bool isCheckinConfirmed { get; set; }
		public bool isTnCsAccepted { get; set; }


		public bool isExtended { get; set; }
		public int extDays { get; set; }
		public string extDate { get; set; }
		public double extCost { get; set; }
		public string signature { get; set; }


		public byte[] QRCodeImage { get; set; }

		public List<Booking> bookings { get; set; }

		public TimeSpan CalcNoDays()
		{
			return CheckOutDate - CheckInDate;
		}

		public int Days()
		{
			return Convert.ToInt32(CalcNoDays().Days);
		}

		public double CalcTotal()
		{
			 double tot = Price*Days();
			return tot;
		}

		public double CalcTax()
		{
			double vat = CalcTotal()*0.15;
			return vat;
		}

		public double CalcTotalCost()
		{
			double totcost = CalcTotal() + CalcTax();
			return totcost;
		}

		public double CalcDeposit()
		{
			double totcost = CalcTotalCost() * .5;
			return totcost;
		}

		//ApplicationDbContext db =new ApplicationDbContext();
		//public int GetTypeID()
		//{
		//	var id = (from d in db.RoomTypes where d.typeID == typeID select d.typeID).Single();
		//	return id;
		//}
	}

	public class Cancel
	{
		public int cancelID { get; set; }
		public string name { get; set; }
		public string surname { get; set; }
		public string email { get; set; }
		public string contact { get; set; }
		public string RefNo { get; set; }
		public string refundOpt { get; set; }
		public string reason { get; set; }
		public string otherReason { get; set; }
		public string status { get; set; }
	}

}