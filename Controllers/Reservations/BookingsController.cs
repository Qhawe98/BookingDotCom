using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Drawing;
using System.Drawing.Imaging;
using System.Dynamic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Web;
using System.Web.Mvc;
using BookingDotCom.Models;
using BookingDotCom.Models.MyBill;
using BookingDotCom.Models.Reservations;
using BookingDotCom.Models.VirtualWallet;
using Microsoft.AspNet.Identity;


namespace BookingDotCom.Controllers.Reservations
{
    public class BookingsController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();
        string UrlLink = "https://2023grp14.azurewebsites.net";


        // GET: Bookings
        public ActionResult Index(string id)
        {
            Booking booking = db.Bookings.Find(id);
            TempData["name"] = booking.name;
            TempData["surname"] = booking.surname;
            TempData["email"] = booking.email;
            TempData["type"] = booking.type;
            TempData["total"] = booking.total;
            TempData["tax"] = booking.tax;
            TempData["totalcost"] = booking.totalcost;
            TempData["deposit"] = booking.deposit;
            TempData["check_InDate"] = booking.check_InDate;
            TempData["check_OutDate"] = booking.check_OutDate;
            TempData["days"] = booking.days;
            TempData["status"] = booking.status;
            TempData["CheckIntatus"] = booking.CheckIntatus;
            return View(booking);
        }

        public ActionResult AdminIndex()
		{
            return View(db.Bookings.ToList());
		}

        public ActionResult SearchRoom(string city)
		{
            if (city != null)
            {
                string input = city;
                string[] parts = input.Split(',');
                string result = parts[0].Trim();

                var airl = db.Hotels.Where(d => d.City == result).ToList();
                var airp = db.Hotels.Where(d => d.City == result).FirstOrDefault();
                return View(airl);
            }
            else
            {
                return View();
            }
        }

        public ActionResult CancelStats()
		{
            ViewBag.reason1 = db.Cancels.Where(d => d.reason == "Bad Service").Count();
            ViewBag.reason2 = db.Cancels.Where(d => d.reason == "No Longer Interested").Count();
            ViewBag.reason3 = db.Cancels.Where(d => d.reason == "Prefer not to say").Count();
            ViewBag.reason4 = db.Cancels.Where(d => d.reason == "Other").Count();
            return View();
		}

        public ActionResult CheckRefNo()
        {
            var user = User.Identity.GetUserName();
            var book = db.Bookings.Where(d => d.email == user && d.CheckedOut==false).ToList();
            return View(book);
        }


        [Authorize]
        public ActionResult CustomerIndex(string refno)
        {
            var bk = db.Bookings.Any(d => d.RefNo == refno);
            if (bk)
			{
                var user = User.Identity.GetUserName();
                return View(db.Bookings.ToList().Where(b => b.RefNo==refno && b.CheckedOut == false));
            }
			else
			{
                TempData["error"] = "Invalid booking reference no.";
                return RedirectToAction("CheckRefNo");
			}
        }

        [Authorize]
        public ActionResult CustomerIndexHis()
        {
            var user = User.Identity.GetUserName();
            return View(db.Bookings.ToList().Where(b => b.email == user && b.CheckedOut == true));
        }

        public ActionResult AssistIndex()
        {
            return View(db.Bookings.ToList());
        }

        // GET: Bookings/Create
        [Authorize]
        public ActionResult Create(int id)
        {
            var user = User.Identity.GetUserName();
            var guest = db.Customers.Where(d => d.Email == user).FirstOrDefault();
            TempData["name"] = guest.FirstName;
            TempData["CustomerID"] = user;

            Session["typeID"] = id;
            var typ = db.RoomTypes.Find(id);
            TempData["type"] = typ.type;
            TempData["typeID"] = typ.typeID;
            TempData["Price"] = typ.Price;
            TempData["Picture"] = typ.Picture;

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "BookingID,typeID,RefNo,name,surname,email,type,Price,Picture,total,totalcost,deposit,tax,CheckOutDate,days,status,CheckIntatus,depositState")] Booking booking, int id, HttpPostedFileBase img_upload,DateTime CheckInDate, string CheckOutD)
        {

            var chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            var stringChars = new char[8];
            var random = new Random();

            for (int i = 0; i < stringChars.Length; i++)
            {
                stringChars[i] = chars[random.Next(chars.Length)];
            }

            var finalString = new String(stringChars);

            var user = User.Identity.GetUserName();
            var customer = db.Customers.Where(d => d.Email == user).FirstOrDefault();
            booking.name = customer.FirstName;
            booking.email = customer.Email;
            booking.surname = customer.LastName;

            var type = db.RoomTypes.Where(d => d.typeID == id).FirstOrDefault();
            booking.typeID = type.typeID;
            booking.Price = type.Price;
            booking.type = type.type;
            booking.Picture = type.Picture;
            booking.CheckOutD = CheckOutD;
            booking.CheckInDate = CheckInDate;

            if (ModelState.IsValid)
            {
                booking.RefNo = finalString;
                booking.tax = Math.Round(booking.CalcTax() + 0.00,0);
                booking.total = Math.Round(booking.CalcTotal() + 0.00,0);
                booking.totalcost = Math.Round(booking.CalcTotalCost() + 0.00,0);
                booking.deposit = Math.Round(booking.CalcDeposit() + 0.00,0);
                booking.status = "Reserved, not yet checked-in";
                booking.depositState = false;
                booking.CheckedIn = false;
                booking.CheckedOut = false;
                booking.days = booking.Days();
                booking.check_InDate = DateTime.Now.ToLongDateString();
                booking.check_OutDate = booking.CheckOutDate.ToLongDateString();
                booking.DepositDate = "";
                booking.bookingtotal= Math.Round(booking.CalcTotalCost(),0);
                booking.BookingID = booking.RefNo;

                if (booking.CheckInDate <= DateTime.Now.Date)
                {
                    ModelState.AddModelError(string.Empty, "Check-in date is invalid because it has passed");
                    return View(booking);
                }
                if (booking.CheckOutDate < booking.CheckInDate)
                {
                    ModelState.AddModelError(string.Empty, "Check-out date entered has passed or comes before the Check-in date");
                    return View(booking);
                }
                if (booking.CheckOutDate == booking.CheckInDate)
                {
                    ModelState.AddModelError(string.Empty, "Check-out date cannot be the same as Check-in date");
                    return View(booking);
                }
                db.Bookings.Add(booking);
                db.SaveChanges();
                SendEmail(booking.RefNo);
                TempData["SuccessMessage"] = "Successfully reserved, please pay deposit and check your emails for your reference number to checkin.";
                return RedirectToAction("CustomerIndex", new {refno=booking.BookingID});
            }
            return View(booking);
        }

        public void SendEmail(string refNo)
        {
            var book = db.Bookings.Where(d => d.RefNo == refNo).FirstOrDefault();
            // Create a MailMessage object
            MailMessage message = new MailMessage("Paramounthotel23@gmail.com", book.email);
            var callbackUrl = Url.Action("Deposit", "Bookings", new { id = book.BookingID }, protocol: Request.Url.Scheme);

            // Set the email subject
            message.Subject = "BOOKING CONFIRMATION";

            // Create an AlternateView object for the HTML body
            var htmlBody = new AlternateView(Server.MapPath("~/Views/Shared/EmailTemplate.cshtml"), "text/html");

            // Add the logo image to the AlternateView
            var logoImage = new LinkedResource(Server.MapPath("~/Images/HotelLogo.jpg"), "image/jpg");
            logoImage.ContentId = "HotelLogo";

            htmlBody.LinkedResources.Add(logoImage);

            // Add the HTML body to the MailMessage
            var stream = htmlBody.ContentStream;
            var reader = new StreamReader(stream);
            var emailBody = reader.ReadToEnd();
            var body = Encoding.UTF8.GetBytes(emailBody);
            emailBody = emailBody.Replace("[Name]", book.name)
                                 .Replace("[RefNo]", book.RefNo)
                                 .Replace("[CheckInDate]", book.CheckInDate.ToString("dd/MM/yyyy"))
                                 .Replace("[CheckOutDate]", book.CheckOutDate.ToString("dd/MM/yyyy"))
                                 .Replace("[RoomType]", book.type)
                                 .Replace("[TotalPrice]", book.bookingtotal.ToString("R0.00"))
                                 .Replace("[Link]", callbackUrl);
            htmlBody = AlternateView.CreateAlternateViewFromString(emailBody, null, "text/html");
            message.AlternateViews.Add(htmlBody);

            // Create a SmtpClient object to send the email
            var smtpClient = new SmtpClient();
            smtpClient.Host = "smtp.gmail.com";
            smtpClient.Port = 587;
            smtpClient.EnableSsl = true;

            NetworkCredential nc = new NetworkCredential("Paramounthotel23@gmail.com", "ypuyplezfpbxrxrl");
            smtpClient.UseDefaultCredentials = false;
            smtpClient.Credentials = nc;
            // Send the email
            smtpClient.Send(message);
        }

        [Authorize]
        public ActionResult Deposit(string id)
        {
            Booking game = db.Bookings.Where(x => x.BookingID == id).FirstOrDefault();

            Bill bill = new Bill();
            bill = db.Bills.Where(b => b.Email == game.email).FirstOrDefault();


            if (game.depositState == true)
            {
                TempData["Success123"] = "Please note that you have already settled you deposit";
                return RedirectToAction("CustomerIndex", new {refno=game.BookingID});
            }
            else
            {
                bill.bookingtotal += game.deposit;
                bill.TotalAmount += bill.bookingtotal;
                bill.Status = "Deposit of R " + bill.TotalAmount + " is due";
                bill.bookingID = game.BookingID;
                db.Entry(bill).State = EntityState.Modified;
                db.Entry(game).State = EntityState.Modified;
                db.SaveChanges();
            }
            TempData["Success123"] = "Your deposit amount has been billed, please proceed to settle the deposit";
            return RedirectToAction("Bill", "Home");
        }

       
        public ActionResult CheckUserIn(string refno)
        {
            Session["BookingID"] = refno;
            var booking = db.Bookings.Where(d=>d.RefNo==refno).FirstOrDefault();

            if (refno == null || booking == null || booking.CheckedOut == true || booking.CheckedIn == true || booking.depositState == false)
            {
                TempData["QRFailure"] = "This QRCode has either already been used to check-in someone before or is invalid!!!";
                return RedirectToAction("QRCode");
            }
            else
            {
                TempData["RefNo"] = booking.RefNo;
                TempData["BookingID"] = booking.BookingID;
                TempData["name"] = booking.name;
                TempData["email"] = booking.email;
                TempData["type"] = booking.type;
                TempData["Price"] = booking.Price;
                TempData["days"] = booking.days;
                TempData["totalcost"] = booking.totalcost;
                TempData["check_InDate"] = booking.check_InDate;
                TempData["check_OutDate"] = booking.check_OutDate;
                return View();
            }
        }

      
        public ActionResult Checkin(string id)
        {
            Booking booking = db.Bookings.Find(id);
            var res = db.Bookings.Where(c => c.BookingID == id).FirstOrDefault();
            var room = db.Rooms.Where(r => r.status == "Available" && r.type == res.type).FirstOrDefault();
            if (db.Rooms.Where(r => r.status == "Available" && r.type == res.type).Count() == 0)
            {
                TempData["QRFailure"] = "Please note that all rooms of this type are currently occupied";
                return RedirectToAction("CheckUserIn", new { refno = booking.BookingID });
            }
            else
            {
                booking.Room = room.RoomNo;
                booking.RoomID = room.roomID;
                booking.RoomKey = room.RoomKey;
                booking.RoomFloor = room.RoomFloor;
                booking.status = "Check-in in progress";
                db.Entry(booking).State = EntityState.Modified;
                db.SaveChanges();

                var callbackUrl = UrlLink+ "/Bookings/ConfirmCheckin?id=" + booking.BookingID;
                MailMessage mm = new MailMessage("Paramounthotel23@gmail.com", booking.email);
                mm.Subject = "Confirm hotel Check In";
                mm.Body = "Hi " + booking.name + ", You have requested to check-in at our hotel." +
                          "<br/><br/>You just requested to check-in by scanning your RQ code at the reception " +
                          "<br/><br/>You have been allocated to " + booking.Room + ", " + booking.RoomFloor +
                          "<br/><br/>Please complete your check-in <a href=\"" + callbackUrl + "\">here<a/>" +
                          "<br/>By agreeing to our hotel terms and conditions" +
                          "<br/><br/>Regards," +
                          "<br/>Hotel Team";
                mm.IsBodyHtml = true;

                SmtpClient smtp = new SmtpClient();
                smtp.Host = "smtp.gmail.com";
                smtp.Port = 587;
                smtp.EnableSsl = true;

                NetworkCredential nc = new NetworkCredential("Paramounthotel23@gmail.com", "ypuyplezfpbxrxrl");
                smtp.UseDefaultCredentials = false;
                smtp.Credentials = nc;
                smtp.Send(mm);
            }
            TempData["QRFailure"] = "The Guest has been allocated to a room "+booking.Room+", "+booking.RoomFloor+". Please tell the guest to check their emails and confirm their check-in";
            return RedirectToAction("QRCode");
        }

        [Authorize]
        public ActionResult ConfirmCheckin(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            Booking booking = db.Bookings.Find(id);

            TempData["BookingID"] = booking.BookingID;
            TempData["CheckInDate"] = booking.check_InDate;
            TempData["CheckOutDate"] = booking.check_OutDate;
            TempData["name"] = booking.name;
            TempData["surname"] = booking.surname;
            TempData["email"] = booking.email;
            TempData["days"] = booking.days;
            TempData["totalcost"] = booking.totalcost;
            TempData["type"] = booking.type;
            TempData["Room"] = booking.Room;
            TempData["RoomFloor"] = booking.RoomFloor;

            if (booking == null)
            {
                return HttpNotFound();
            }
            return View(booking);
        }

        [HttpPost]
        public ActionResult ConfirmCheckin(string id, bool regulations)
        {
            var booking = db.Bookings.Find(id);
            var room = db.Rooms.Where(r => r.status == "Available" && r.type == booking.type).FirstOrDefault();
            if (regulations == false)
            {
                ModelState.AddModelError(String.Empty, "Please accept our hotel terms and conditions to proceed!!!");
                return View(booking);
            }
            if (booking.CheckedIn == true)
            {
                ModelState.AddModelError(String.Empty, "This QR code has already been used to check-in!!!");
                return View(booking);
            }
            if (db.Rooms.Where(r => r.status == "Available" && r.type == booking.type).Count() == 0)
            {
                ModelState.AddModelError(string.Empty, "Please note that all rooms of this type are currently occupied");
                return View(booking);
            }
            else
            {
                room.status = "Occupied";
                booking.isCheckinConfirmed = true;
                booking.status = "CHECKED IN";
                booking.CheckedIn = true;
                booking.isTnCsAccepted = true;
                db.Entry(booking).State = EntityState.Modified;
                db.Entry(room).State = EntityState.Modified;
                db.SaveChanges();
                TempData["Success123"] = "You have successfully checked in.";
                return RedirectToAction("CustomerIndex", new { refno = booking.RefNo });
            }
        }


        public ActionResult ExtendStay(string id)
        {
            Booking booking = db.Bookings.Find(id);
            TempData["BookingID"] = booking.BookingID;
            TempData["CheckInDate"] = booking.check_InDate;
            TempData["CheckOutDate"] = booking.check_OutDate;
            TempData["name"] = booking.name;
            TempData["surname"] = booking.surname;
            TempData["email"] = booking.email;
            TempData["days"] = booking.days;
            TempData["totalcost"] = booking.totalcost;
            TempData["type"] = booking.type;
            TempData["Room"] = booking.Room;
            TempData["RoomFloor"] = booking.RoomFloor;
            TempData["price"] = booking.Price;
            ViewBag.Date = booking.CheckOutD;
            return View();
        }


        [HttpPost]
        public ActionResult ExtendStay(DateTime date, string id, double total, int days, string payment)
        {
            var booking = db.Bookings.Find(id);
            booking.isExtended = true;
            booking.extDays = days;
            booking.extCost = total;
            booking.extDate = date.ToLongDateString();

            var wallet = db.Wallets.Where(d => d.Email == booking.email).FirstOrDefault();
            var Checkwallet = db.Wallets.Any(d => d.Email == booking.email&&d.amount>=total);

			if (payment == "wallet")
			{
				if (!Checkwallet)
				{
                    TempData["ExtendStay"] = "Your have insufficient funds in your virtual wallet to proceed with this payment method, please try another method";
                    return RedirectToAction("ExtendStay", "Bookings", new { id = booking.RefNo });
                }
				else
				{
                    wallet.amount -= total;
                    MailMessage mm = new MailMessage("Paramounthotel23@gmail.com", booking.email);
                    mm.Subject = "Hotel Extention";
                    mm.Body = "Hi " + booking.name + "," +
                              "<br/><br/>Thank you for extending a stay with us" +
                              "<br/><br/>Reservation has been exted with further " + days + " day(s) with the extension cost of " + total.ToString("R0.00") +
                              "<br/>We're pleased to have you in our hotel" +
                              "<br/><br/>Regards, " +
                              "<br/>Hotel Team";
                    mm.IsBodyHtml = true;

                    SmtpClient smtp = new SmtpClient();
                    smtp.Host = "smtp.gmail.com";
                    smtp.Port = 587;
                    smtp.EnableSsl = true;

                    NetworkCredential nc = new NetworkCredential("Paramounthotel23@gmail.com", "ypuyplezfpbxrxrl");
                    smtp.UseDefaultCredentials = false;
                    smtp.Credentials = nc;
                    smtp.Send(mm);
                    db.Entry(wallet).State = EntityState.Modified;
                    db.Entry(booking).State = EntityState.Modified;
                    db.SaveChanges();
                    TempData["Extend"] = "You have successfully extended your stay. NOTE: "+total.ToString("R0.00")+" has be deducted from your virtual wallet";
                    return RedirectToAction("CustomerIndex", "Bookings", new { refno = booking.RefNo});
                }

			}
			else
			{
                db.Entry(booking).State = EntityState.Modified;
                db.SaveChanges();

                TempData["Extend"] = "You have successfully extended your stay";
                return RedirectToAction("Extend", "PaymentBook", new { refno = booking.RefNo, TotalPrice = total, email = booking.email });
            }
        }

        public ActionResult CheckUserOut(string refNo)
        {
                if (refNo != null)
                {
                var booking = db.Bookings.Where(d => d.RefNo == refNo).ToList();
                    return booking != null ? View(booking) : View();
                }
                return View();
        }



        public ActionResult CheckOut(string refNo, string signature)
        {
            Booking booking = db.Bookings.Where(d=>d.RefNo==refNo).FirstOrDefault();
            var res = db.Bookings.Where(d => d.RefNo == refNo).FirstOrDefault();
            var room = db.Rooms.Where(r => r.roomID == res.RoomID).FirstOrDefault();
            booking.status = "CHECKED OUT";
            room.status = "Available";
            booking.CheckedOut = true;
            booking.signature = signature;
            db.Entry(booking).State = EntityState.Modified;
            db.Entry(room).State = EntityState.Modified;
            db.SaveChanges();

            var callbackUrl = UrlLink + "/Bookings/BookingDetails?refNo="+refNo;
            MailMessage mm = new MailMessage("Paramounthotel23@gmail.com", booking.email);
            mm.Subject = "Check-Out";
            mm.Body = "Hi " + booking.name +
                      "<br/><br/>Thank you for staying with us. please visit again." +
                      "<br/><br/>You can view your booking report <a href=\"" + callbackUrl + "\">here<a/> " +
                      "<br/><br/>Regards," +
                      "<br/>Hotel Team";
            mm.IsBodyHtml = true;

            SmtpClient smtp = new SmtpClient();
            smtp.Host = "smtp.gmail.com";
            smtp.Port = 587;
            smtp.EnableSsl = true;

            NetworkCredential nc = new NetworkCredential("Paramounthotel23@gmail.com", "ypuyplezfpbxrxrl");
            smtp.UseDefaultCredentials = false;
            smtp.Credentials = nc;
            smtp.Send(mm);
            TempData["QRSuccessOut"] = "The keys has been handed over to the administrator and the guest has been successfuly checked out!!!";
            return RedirectToAction("QRCodeOut");
        }

        public ActionResult QRCode()
		{
            return View();
		}

        public ActionResult QRCodeOut(string refNo)
        {
            var booking = db.Bookings.Where(d => d.RefNo == refNo && d.CheckedIn == true && d.CheckedOut == false).ToList();
            if (refNo != null && booking != null)
            {
                return View(booking);
			}
			else if(booking == null)
			{
                TempData["QRSuccessOut"] = "Enter a valid booking reference number!";
                return View();
            }
			else
			{
                return View();
            }
        }


        public ActionResult MyQRCode(string id)
		{
            return View(db.Bookings.ToList().Where(d=>d.BookingID==id));
        }


        public ActionResult BookingDetails(string refNo)
		{
            return View(db.Bookings.Where(d=>d.RefNo==refNo).ToList());
		}


        public ActionResult Capture()
        {
            var stream = Request.InputStream;
            string dump;
            using (var reader = new StreamReader(stream))
            {
                dump = reader.ReadToEnd();
                DateTime nm = DateTime.Now;
                string date = nm.ToString("yyyymmddMMss");
                var path = Server.MapPath("~/WebImages/" + date + "test.jpg");
                System.IO.File.WriteAllBytes(path, String_To_Bytes2(dump));
                ViewData["path"] = date + "test.jpg";
                Session["val"] = date + "test.jpg";
            }
            return View("Index");
        }

        private byte[] String_To_Bytes2(string strInput)
        {
            int numBytes = (strInput.Length) / 2;
            byte[] bytes = new byte[numBytes];
            for (int x = 0; x < numBytes; ++x)
            {
                bytes[x] = Convert.ToByte(strInput.Substring(x * 2, 2), 16);
            }
            return bytes;
        }

        public ActionResult ScanToConfirm()
        {
            string[] allimage = System.IO.Directory.GetFiles(Server.MapPath("~/Content/Images/"));
            if (allimage.Length > 0)
            {
                List<string> base64text = new List<string>();
                foreach (var item in allimage)
                {
                    base64text.Add(System.IO.File.ReadAllText(item.ToString()));
                }
                ViewBag.Images = base64text;
            }
            return View();
        }


        [HttpPost]
        public void SaveImage(string base64image)
        {
            System.IO.File.WriteAllText(Server.MapPath("~/Content/Images/" + DateTime.Now.ToString("yyyyMMdd_hhmmss") + ".jpeg"), base64image);

        }

       
   

        [Authorize]
        public ActionResult AddToBill(string id)
        {
            Booking game = db.Bookings.Where(x => x.BookingID == id).FirstOrDefault();

            ReserveBill bill = new ReserveBill();
            bill = db.ReserveBills.Where(b => b.Email == game.email).FirstOrDefault();

            if (game.paymentState == true)
            {
                TempData["Success123"] = "Please note that you have already settled the ramainder of the bill";
                return RedirectToAction("CustomerIndex", "Bookings");
            }
            else
            {
                double amount = game.bookingtotal;
                bill.bookingtotal += amount;
                bill.bookingExtend += game.extCost;
                bill.TotalAmount += (bill.bookingtotal + bill.bookingExtend);
                bill.Status = "Amount of R " + bill.TotalAmount + " is due";
                game.status = "Remainding amount due has been billed";
                bill.bookingID = game.BookingID;
                db.Entry(bill).State = EntityState.Modified;
                db.Entry(game).State = EntityState.Modified;
                db.SaveChanges();
            }
            TempData["Success123"] = "Your amount has been billed, please proceed to payment";
            return RedirectToAction("ReserveBill", "Home");
        }

        public ActionResult BookingInvoice(string id)
		{
            return View(db.Bookings.ToList().Where(d=>d.BookingID==id));
		}

        public ActionResult Invoice(string id)
        {
            var book=db.Bookings.Where(d=>d.BookingID==id).ToList();
            return View(book);
        }


        public ActionResult Cancel()
		{
            return View();
		}

		[HttpPost]
        public ActionResult Cancel(string refNo)
        {
            var booking = db.Bookings.Any(d => d.RefNo == refNo && d.CheckedIn==false && d.CheckedOut==false);
			if (booking==true)
			{
                return RedirectToAction("CancelReason", new {refNo=refNo});
			}
			else
			{
                TempData["Cancel"] = "No booking of that reference number was found";
                return View();
			}
        }

        public ActionResult CancelReason(string refNo)
		{
            var b = db.Bookings.Where(d => d.RefNo == refNo).FirstOrDefault();
            ViewBag.name = b.name;
            ViewBag.surname = b.surname;
            ViewBag.email = b.email;
            ViewBag.RefNo = b.RefNo;
            return View();
		}

		[HttpPost]        
        public ActionResult CancelReason(Cancel c, string refNo)
        {
            var b = db.Bookings.Where(d => d.RefNo == refNo).FirstOrDefault();
            var W = db.Wallets.Where(d => d.Email == b.email).FirstOrDefault();
            Cancel cancel = new Cancel();
            
            if (c.refundOpt == "Get 50% back")
			{
                cancel.name = b.name;
                cancel.surname = b.surname;
                cancel.email = b.email;
                cancel.RefNo = b.RefNo;

                if (c.otherReason != null)
                {
                    cancel.otherReason = c.otherReason;
                }
                cancel.reason = c.reason;

                W.amount = b.totalcost/2;

                b.status = "!!! CANCELLED !!!";
                cancel.status = "CANCELLED";
                db.Entry(b).State = EntityState.Modified;
                db.Entry(W).State = EntityState.Modified;
                db.Cancels.Add(cancel);
                db.SaveChanges();
                TempData["SuccessMessage"] = "Reservation No: " + b.RefNo + ", has been cancelled. " + b.totalcost.ToString("R 0.00")+" has been added to your virtual wallet after 50% cancellation penalties";
            }
            else if (c.refundOpt == "Sell my reservation")
            {
				if (db.Sells.Any(d => d.RefNo == b.RefNo) == true)
				{
                    TempData["Home"] = "Reservation cannot be sold more than once";
                    return RedirectToAction("Index","Home");
                }
				else
				{
                    Sell s = new Sell();
                    s.Surname = b.surname;
                    s.Name = b.name;
                    s.Email = b.email;

                    s.amount = b.totalcost;
                    s.isBought = false;
                    s.reason = c.reason;
                    s.RefNo = b.RefNo;
                    s.startDate = b.CheckInDate;
                    s.type = b.type;
                    s.numDays = b.days;

                    W.pendingSale += 1;

                    b.status = "!!! Awaiting buyer !!!";

                    db.Sells.Add(s);
                    db.Entry(b).State = EntityState.Modified;
                    db.Entry(W).State = EntityState.Modified;
                    db.SaveChanges();
                    TempData["SuccessMessage"] = "Reservation No: " + b.RefNo + ", has been been put on sale, other guests can find and purchase your hotel spot for the day you booked";
                }
               
            }
            return RedirectToAction("CustomerIndex", new {refNo=b.RefNo});
        }

        public ActionResult SearchSell()
		{
            return View();
		}

		[HttpPost]
        public ActionResult SearchSell(string type, DateTime startDate, DateTime endDate)
		{
            if(startDate != null)
			{
                return RedirectToAction("OnSale", new { type = type, startDate = startDate, endDate = endDate });
			}
			else
			{
                return View();
            }
        }

		public ActionResult OnSale(string type, DateTime startDate, DateTime endDate)
		{
            if(db.Sells.Any(d => d.isBought == false && d.type == type && d.startDate >= startDate && d.startDate <= endDate) == true)
			{
                return View(db.Sells.ToList().Where(d => d.isBought == false && d.type == type && d.startDate >= startDate && d.startDate <= endDate));
			}
			else
			{
                TempData["Search"] = "No reservation was found";
                return RedirectToAction("SearchSell");
            }

        }

        public ActionResult TakeOver(int id)
		{

            var user = User.Identity.GetUserName();
            var customer = db.Customers.Where(d => d.Email == user).FirstOrDefault();
            ViewBag.name = customer.FirstName;
            ViewBag.email = customer.Email;
            ViewBag.surname = customer.LastName;
            var b = db.Sells.Find(id);
            ViewBag.price = b.amount;
            return View();
		}

		[HttpPost]
        public ActionResult TakeOver(int id, string refNo, Booking book)
		{
            var booking = db.Bookings.Where(d => d.RefNo == refNo).FirstOrDefault();
            booking.name = book.name;
            booking.email = book.email;
            booking.surname = book.surname;
            db.Entry(booking).State = EntityState.Modified;
            db.SaveChanges();
            return RedirectToAction("TakeOver","PaymentBook", new { refNo = booking.BookingID, id=id,TotalPrice=booking.bookingtotal});;
		}

        public ActionResult Wallet()
		{
            var user=User.Identity.GetUserName();
            return View(db.Wallets.Where(d => d.Email == user).ToList());
		}
	}
}
