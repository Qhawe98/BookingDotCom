using BookingDotCom.Models;
using Microsoft.AspNet.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BookingDotCom.Controllers
{
	public class HomeController : Controller
	{
		ApplicationDbContext db = new ApplicationDbContext();
		public ActionResult Index()
		{
			return View();
		}

		public ActionResult About()
		{
			ViewBag.Message = "Your application description page.";

			return View();
		}

		public ActionResult Contact()
		{
			ViewBag.Message = "Your contact page.";

			return View();
		}


		[Authorize]
		public ActionResult Bill()
		{
			var user = User.Identity.GetUserName();
			var bill = db.Bills.Where(b => b.Email == user);
			return View(bill);
		}

		[Authorize]
		public ActionResult ReserveBill()
		{
			var user = User.Identity.GetUserName();
			var bill = db.ReserveBills.Where(b => b.Email == user);
			return View(bill);
		}
	}
}