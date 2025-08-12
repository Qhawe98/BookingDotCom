using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using BookingDotCom.Models;
using BookingDotCom.Models.HotelDetails;

namespace BookingDotCom.Controllers.HotelDetails
{
	public class RoomsController : Controller
	{
		private ApplicationDbContext db = new ApplicationDbContext();

		// GET: Rooms
		public ActionResult Index(int id)
		{
			var rooms = db.Rooms;
			return View(rooms.ToList());
		}

		// GET: Rooms/Details/5
		public ActionResult Details(int? id)
		{
			if (id == null)
			{
				return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
			}
			Room room = db.Rooms.Find(id);
			if (room == null)
			{
				return HttpNotFound();
			}
			return View(room);
		}

		// GET: Rooms/Delete/5
		public ActionResult Delete(int? id)
		{
			if (id == null)
			{
				return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
			}
			Room room = db.Rooms.Find(id);
			if (room == null)
			{
				return HttpNotFound();
			}
			return View(room);
		}

		// POST: Rooms/Delete/5
		[HttpPost, ActionName("Delete")]
		[ValidateAntiForgeryToken]
		public ActionResult DeleteConfirmed(int id)
		{
			Room room = db.Rooms.Find(id);
			db.Rooms.Remove(room);
			db.SaveChanges();
			return RedirectToAction("Index");
		}

		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				db.Dispose();
			}
			base.Dispose(disposing);
		}
	}
}
