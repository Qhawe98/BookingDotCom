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
    public class RoomTypesController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // GET: RoomTypes
        public ActionResult Index(int id)
        {
            ViewBag.Id = id;
            return View(db.RoomTypes.ToList().Where(d => d.hotelId == id));
        }

        //public ActionResult SearchRoom(int? typeId, int? child, int? adult, int? people)
        //{
        //    var rooms = db.RoomTypes.Where(m => m.typeID == typeId && m.adultNo == adult && m.kidsNo == child && m.peopleNo==people);

        //    return View(rooms.ToList().Where(x => x.typeID == typeId  && x.adultNo <= adult && x.kidsNo <= child && x.peopleNo==people));
        //}

        // GET: RoomTypes/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            RoomType roomType = db.RoomTypes.Find(id);
            if (roomType == null)
            {
                return HttpNotFound();
            }
            return View(roomType);
        }

        // GET: RoomTypes/Create
        public ActionResult Create(int id)
        {
            ViewBag.Id = id;
            return View();
        }

        // POST: RoomTypes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "typeID,type,peopleNo,Picture,Price,Description,typeFloor")] RoomType room, HttpPostedFileBase img_upload, int id)
        {
            byte[] data = null;
            data = new byte[img_upload.ContentLength];
            img_upload.InputStream.Read(data, 0, img_upload.ContentLength);
            room.Picture = data;

            var types = db.RoomTypes.Any(d => d.type == room.type);

            if (ModelState.IsValid)
            {
                room.hotelId = id;
                db.RoomTypes.Add(room);
                db.SaveChanges();
                CreateRooms(room.typeID);
                return RedirectToAction("Index", new { id = id });

            }

            return View(room);
        }

        public void CreateRooms(int id)
        {
            var room = db.RoomTypes.Find(id);
            for (int i = 1; i < 3; i++)
            {
                Room room1 = new Room();
                room1.RoomFloor = "Floor#" + room.typeFloor;
                room1.type = room.type;
                room1.hotelId = room.hotelId;
                room1.typeId = id;

                string num = room.type;
                string strNum = num.Substring(0, 3);

                room1.roomID = i;
                room1.RoomNo = "Room " + strNum + new Random().Next(1, 9999);
                room1.status = "Available";
                room1.RoomKey = "KeyFor-" + "Room" + strNum + new Random().Next(1, 9999);
                db.Rooms.Add(room1);
                db.SaveChanges();
            }
        }

        // GET: RoomTypes/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            RoomType roomType = db.RoomTypes.Find(id);
            if (roomType == null)
            {
                return HttpNotFound();
            }
            return View(roomType);
        }

        // POST: RoomTypes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "typeID,type,peopleNo,Picture,Price,Description,typeFloor")] RoomType roomType, HttpPostedFileBase img_upload)
        {
            byte[] data = null;
            data = new byte[img_upload.ContentLength];
            img_upload.InputStream.Read(data, 0, img_upload.ContentLength);
            roomType.Picture = data;

            if (ModelState.IsValid)
            {

                db.Entry(roomType).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(roomType);
        }

        // GET: RoomTypes/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            RoomType roomType = db.RoomTypes.Find(id);
            if (roomType == null)
            {
                return HttpNotFound();
            }
            return View(roomType);
        }

        // POST: RoomTypes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            RoomType roomType = db.RoomTypes.Find(id);
            db.RoomTypes.Remove(roomType);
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
