using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Mvc;
using BookingDotCom.Models;
using BookingDotCom.Models.Flights;

namespace BookingDotCom.Controllers.Flights
{
    public class AirlinesController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // GET: Airlines
        public ActionResult Index()
        {
            return View(db.Airlines.ToList());
        }

        public ActionResult AdminIndex()
        {
            return View(db.Flights.ToList());
        }

        public ActionResult SearchFlight()
        {
             return View();
        }

		[HttpPost]
		[Authorize]        
        public ActionResult SearchFlight(string departure = null, string destination = null, DateTime? date = null, string distance = null, string duration = null)
        {
            string dates = date.HasValue ? date.Value.ToLongDateString() : "null";
            //Duration Conversion
            string durationString = duration;
            double dura = 0.0;

            Match match = Regex.Match(durationString, @"(\d+)\s*hours?\s*(\d+)?\s*mins?");
            if (match.Success)
            {
                int hours = int.Parse(match.Groups[1].Value);
                int mins = match.Groups[2].Success ? int.Parse(match.Groups[2].Value) : 0;

                dura = hours + (mins / 60.0);
            }


            //Distance Conversion
            string distanceString = distance;
            if (distanceString.Contains(","))
            {
                distanceString = distanceString.Replace(",", "").TrimEnd('k', 'm');
            }
            else
            {
                distanceString = distanceString.Replace(".", ",").TrimEnd('k', 'm');
            }
            double dist = double.Parse(distanceString);

            string input = departure;
            string[] parts = input.Split(',');
            string result = parts[0].Trim();

            string input1 = destination;
            string[] parts1 = input1.Split(',');
            string result1 = parts1[0].Trim();

            var airl = db.Airlines.Where(d => d.City == result).ToList();
            var airp = db.Airports.Where(d => d.City == result).FirstOrDefault();

            ViewBag.Airport = airp.Name;
            ViewBag.Destination = result1;
            ViewBag.Distance = dist;
            ViewBag.Duration = Math.Round(dura, 1);
            ViewBag.Date = dates;
            ViewBag.Time = DateTime.Now.AddHours(2).ToLongTimeString();
            return View(airl);
        }



        // GET: Airlines/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Airline airline = db.Airlines.Find(id);
            if (airline == null)
            {
                return HttpNotFound();
            }
            return View(airline);
        }

        // GET: Airlines/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Airlines/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Id,Name,Code,City,Country,TimeZone,Picture,PriceFirstClass,PriceEconomy,IsInternational")] Airline airline, HttpPostedFileBase img_upload)
        {
            byte[] data = null;
            data = new byte[img_upload.ContentLength];
            img_upload.InputStream.Read(data, 0, img_upload.ContentLength);
            airline.Picture = data;
            if (ModelState.IsValid)
            {
                db.Airlines.Add(airline);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(airline);
        }

        // GET: Airlines/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Airline airline = db.Airlines.Find(id);
            if (airline == null)
            {
                return HttpNotFound();
            }
            return View(airline);
        }

        // POST: Airlines/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Id,Name,Code,City,Country,TimeZone,Picture,PriceFirstClass,PriceEconomy,IsInternational")] Airline airline, HttpPostedFileBase img_upload)
        {
            byte[] data = null;
            data = new byte[img_upload.ContentLength];
            img_upload.InputStream.Read(data, 0, img_upload.ContentLength);
            airline.Picture = data;

            if (ModelState.IsValid)
            {
                db.Entry(airline).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(airline);
        }

        // GET: Airlines/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Airline airline = db.Airlines.Find(id);
            if (airline == null)
            {
                return HttpNotFound();
            }
            return View(airline);
        }

        // POST: Airlines/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Airline airline = db.Airlines.Find(id);
            db.Airlines.Remove(airline);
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

        public ActionResult BookFlight(int? id, string airport=null, string destination=null, string date=null, string time=null, double? total=null)
        {
            var airl = db.Airlines.Where(d => d.Id == id).ToList();
            ViewBag.Date = date;
            ViewBag.Time = time;
            ViewBag.Airport = airport;
            ViewBag.Destination = destination;
            ViewBag.Price = total;
            return View(airl);
        }

        [HttpPost]
        public ActionResult BookFlight(int? id, string airport, string destination, string date, string time, double total, string name, string email)
        {
            var airl = db.Airlines.Where(d => d.Id == id).FirstOrDefault();
            var air = db.Airports.Where(d => d.Name == airport).FirstOrDefault();
            Flight f = new Flight
            {
                AirlineId = airl.Id,
                AirportId = air.Id,
                PricePerSeat = total,
                Email = email,
                Name = name,
                date = date,
                time = time,
                departure = airl.City,
                destination = destination
            };
            db.Flights.Add(f);
            db.SaveChanges();
            return RedirectToAction("Seats", new {id=f.Id});
        }

        public ActionResult Seats(int id)
        {
            var book = db.Flights.Where(d => d.Id == id).ToList();
            return View(book);
        }

		[HttpPost]
        public ActionResult Seats(int id, string seat)
        {
            var book = db.Flights.Where(d => d.Id == id).FirstOrDefault();
            book.seat = seat;
            db.Entry(book).State = EntityState.Modified;
            db.SaveChanges();
            return RedirectToAction("Flight","PaymentBook", new { TotalPrice=book.PricePerSeat,id = book.Id});
        }
        public ActionResult Ticket(int id, string seat)
        {
            var book = db.Flights.Where(d => d.Id == id).ToList();
            return View(book);
        }

        public ActionResult Board(string code=null)
		{
			if (code != null)
			{
                var check = db.Flights.Any(d => d.Code == code && d.isBoarded == false);
                if (check)
                {
                    var book = db.Flights.Where(d => d.Code == code).FirstOrDefault();
                    book.isBoarded = true;
                    TempData["Board"] = "Passenger has been granted pass and boarded";
                    db.Entry(book).State = EntityState.Modified;
                    db.SaveChanges();
                    return View();
                }
                else
                {
                    TempData["Board"] = "Invalid boarding code";
                    return View();
                }
            }
			else
			{
                return View();
            }
        }
    }
}
