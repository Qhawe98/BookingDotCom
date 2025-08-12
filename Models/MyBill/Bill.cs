using BookingDotCom.Models.HotelDetails;
using BookingDotCom.Models.Reservations;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace BookingDotCom.Models.MyBill
{
    public class Bill
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public string billID { get; set; }
		public string bookingID { get; set; }

        [DisplayName("Reg. Number")]
        public string RegNo { get; set; }

        [DisplayName("Email")]
        public string Email { get; set; }

        [DisplayName("Name")]
        public string Name { get; set; }

        [DisplayName("Surname")]
        public string Surname { get; set; }

        [DisplayName("Reg. Number")]
        public string BillCode { get; set; }

        [Display(Name = "Order Amount")]
        [DisplayFormat(DataFormatString = "{0: 0.00}")]
        public double bookingtotal { get; set; } = 0.00;

        [Display(Name = "Total Amount")]
        [DisplayFormat(DataFormatString = "{0: 0.00}")]
        public double TotalAmount { get; set; } = 0.00;

        [Display(Name = "Status")]
        public string Status { get; set; }
    }


    public class ReserveBill
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public string billID { get; set; }
        public string bookingID { get; set; }

        [DisplayName("Reg. Number")]
        public string RegNo { get; set; }

        [DisplayName("Email")]
        public string Email { get; set; }

        [DisplayName("Name")]
        public string Name { get; set; }

        [DisplayName("Surname")]
        public string Surname { get; set; }

        [DisplayName("Reg. Number")]
        public string BillCode { get; set; }

        [Display(Name = "Booking Amount")]
        [DisplayFormat(DataFormatString = "{0: 0.00}")]
        public double bookingtotal { get; set; } = 0.00;

        [Display(Name = "Extend Amount")]
        [DisplayFormat(DataFormatString = "{0: 0.00}")]
        public double bookingExtend { get; set; } = 0.00;

        [Display(Name = "Total Amount")]
        [DisplayFormat(DataFormatString = "{0: 0.00}")]
        public double TotalAmount { get; set; } = 0.00;

        [Display(Name = "Status")]
        public string Status { get; set; }

		public List<Booking> bookings { get; set; }
	}
}