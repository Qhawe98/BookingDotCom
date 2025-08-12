using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using PayFast;
using PayFast.AspNet;
using BookingDotCom.Models;
using System.Configuration;
using Microsoft.AspNet.Identity;
using BookingDotCom.Models.MyBill;
using System.Data.Entity;
using System.Net.Mail;
using System.Net;
using System.Threading.Tasks;
using ZXing;
using System.Drawing;
using System.IO;
using System.Drawing.Imaging;

namespace BookingDotCom.Controllers.Payment
{
    public class PaymentBookController : Controller
    {
        // GET: PaymentBook
        private ApplicationDbContext db = new ApplicationDbContext();
        //Cart_Service cartService = new Cart_Service();
        string UrlLink = "https://2023grp14.azurewebsites.net";

        public PaymentBookController()
        {
            this.payFastSettings = new PayFastSettings();
            this.payFastSettings.MerchantId = ConfigurationManager.AppSettings["MerchantId"];
            this.payFastSettings.MerchantKey = ConfigurationManager.AppSettings["MerchantKey"];
            this.payFastSettings.PassPhrase = ConfigurationManager.AppSettings["PassPhrase"];
            this.payFastSettings.ProcessUrl = ConfigurationManager.AppSettings["ProcessUrl"];
            this.payFastSettings.ValidateUrl = ConfigurationManager.AppSettings["ValidateUrl"];
            this.payFastSettings.ReturnUrl = ConfigurationManager.AppSettings["ReturnUrl"];
            this.payFastSettings.CancelUrl = ConfigurationManager.AppSettings["CancelUrl"];
            this.payFastSettings.NotifyUrl = ConfigurationManager.AppSettings["NotifyUrl"];
        }

        //Payment
        #region Fields

        private readonly PayFastSettings payFastSettings;

        #endregion Fields

        #region Constructor

        //public ApprovedOwnersController()
        //{

        //}

        #endregion Constructor

        #region Methods


        public ActionResult Recurring()
        {
            var recurringRequest = new PayFastRequest(this.payFastSettings.PassPhrase);

            // Merchant Details
            recurringRequest.merchant_id = this.payFastSettings.MerchantId;
            recurringRequest.merchant_key = this.payFastSettings.MerchantKey;
            recurringRequest.return_url = this.payFastSettings.ReturnUrl;
            recurringRequest.cancel_url = this.payFastSettings.CancelUrl;
            recurringRequest.notify_url = this.payFastSettings.NotifyUrl;

            // Buyer Details
            recurringRequest.email_address = "loongohthabethe@gmail.com";

            // Transaction Details
            recurringRequest.m_payment_id = "8d00bf49-e979-4004-228c-08d452b86380";
            recurringRequest.amount = 20;
            recurringRequest.item_name = "Recurring Option";
            recurringRequest.item_description = "Hotel Reservation";

            // Transaction Options
            recurringRequest.email_confirmation = true;
            recurringRequest.confirmation_address = "Paramounthotel23@gmail.com";

            // Recurring Billing Details
            recurringRequest.subscription_type = SubscriptionType.Subscription;
            recurringRequest.billing_date = DateTime.Now;
            recurringRequest.recurring_amount = 20;
            recurringRequest.frequency = BillingFrequency.Monthly;
            recurringRequest.cycles = 0;

            var redirectUrl = $"{this.payFastSettings.ProcessUrl}{recurringRequest.ToString()}";

            return Redirect(redirectUrl);
        }

        public ActionResult Extend(string refno,double TotalPrice)
        {
            var onceOffRequest = new PayFastRequest(this.payFastSettings.PassPhrase);
            //string BillId = Session["billId"].ToString();


            double amount = TotalPrice;

            var booking = db.Bookings.Where(d => d.RefNo == refno).FirstOrDefault();

            MailMessage mm = new MailMessage("Paramounthotel23@gmail.com", booking.email);
            mm.Subject = "Hotel Extention";
            mm.Body = "Hi " + booking.name + "," +
                      "<br/><br/>Thank you for extending a stay with us"+
                      "<br/><br/>Reservation has been exted with further " +booking.extDays+" day(s) with the extension cost of "+booking.extCost.ToString("R0.00")+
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

            double TotalAmount = TotalPrice;

            // Merchant Details
            onceOffRequest.merchant_id = this.payFastSettings.MerchantId;
            onceOffRequest.merchant_key = this.payFastSettings.MerchantKey;
            onceOffRequest.return_url = UrlLink + "/Bookings/CustomerIndex?refNo=" + booking.RefNo;
            onceOffRequest.cancel_url = this.payFastSettings.CancelUrl;
            onceOffRequest.notify_url = this.payFastSettings.NotifyUrl;

            // Buyer Details

            onceOffRequest.email_address = "sbtu01@payfast.co.za";
            //onceOffRequest.email_address = "sbtu01@payfast.co.za";

            // Transaction Details
            onceOffRequest.m_payment_id = "";
            onceOffRequest.amount = TotalAmount;
            onceOffRequest.item_name = "Hotel reservation payment";
            onceOffRequest.item_description = "HOTEL RESERVATION";

            // BusinessLogic.UpdateRoomsAvailable(roomBooking.RoomId);
            // Transaction Options
            onceOffRequest.email_confirmation = true;
            onceOffRequest.confirmation_address = "sbtu01@payfast.co.za";

            var redirectUrl = $"{this.payFastSettings.ProcessUrl}{onceOffRequest.ToString()}";
            //cartService.EmptyCart();

            return Redirect(redirectUrl);
        }


        public ActionResult OnceOff(double TotalPrice)
        {
            var onceOffRequest = new PayFastRequest(this.payFastSettings.PassPhrase);
            //string BillId = Session["billId"].ToString();


            var user = User.Identity.GetUserName();
            var customer = db.Customers.Where(d => d.Email == user).FirstOrDefault();



            Bill mybill = new Bill();
            mybill = db.Bills.Where(b => b.Email == customer.Email).FirstOrDefault();

            var gameOrder = db.Bookings.Where(b => b.BookingID == mybill.bookingID.ToString()).FirstOrDefault();
            gameOrder.depositState = true;
            gameOrder.bookingtotal -= TotalPrice;
            gameOrder.status = "Deposit paid, not yet checked in";
            gameOrder.DepositDate = DateTime.Now.ToLongDateString();

            double amount = mybill.TotalAmount;

            string refNo = gameOrder.BookingID;
            var QRLink = UrlLink+"/Bookings/MyQRCode?id=" + gameOrder.BookingID;
            var writer = new BarcodeWriter();
            writer.Format = BarcodeFormat.QR_CODE;
            var result = writer.Write(refNo.ToString());
            string path = Server.MapPath("~/Images/QRImage"+new Random().Next(1,9999)+".jpeg");
            var barcodeBitmap = new Bitmap(result);

            using (MemoryStream memory = new MemoryStream())
            {
                using (FileStream fs = new FileStream(path, FileMode.Create, FileAccess.ReadWrite))
                {
                    barcodeBitmap.Save(memory, ImageFormat.Jpeg);
                    gameOrder.QRCodeImage = memory.ToArray();
                    fs.Write(gameOrder.QRCodeImage, 0, gameOrder.QRCodeImage.Length);
                }
            }

            
            MailMessage mm = new MailMessage("Paramounthotel23@gmail.com", customer.Email);
            mm.Subject = "Hotel Reservation Deposit";
            mm.Body = "Hi " + customer.FirstName + ", Thank you settling your deposit." +
                      "<br/><br/>Total deposit paid : R " +amount +".00"+
                      "<br/><br/>Please produce this <a href=\"" + QRLink + "\">QR Code!<a/> when you come to check-in" +
                      "<br/>Our hotel cannot wait to have you as a guest. Please be ready to provide your deposit ref no. when you come to check-in" +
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

            mybill.bookingtotal = 0;
            mybill.TotalAmount = 0;
            mybill.Status = "No funds due!";
            db.Entry(mybill).State = EntityState.Modified;
            db.Entry(gameOrder).State = EntityState.Modified;
            db.SaveChanges();


            double TotalAmount = TotalPrice;

            // Merchant Details
            onceOffRequest.merchant_id = this.payFastSettings.MerchantId;
            onceOffRequest.merchant_key = this.payFastSettings.MerchantKey;
            onceOffRequest.return_url = UrlLink + "/Bookings/BookingInvoice?id=" + gameOrder.BookingID;
            onceOffRequest.cancel_url = this.payFastSettings.CancelUrl;
            onceOffRequest.notify_url = this.payFastSettings.NotifyUrl;

            // Buyer Details

            onceOffRequest.email_address = "sbtu01@payfast.co.za";
            //onceOffRequest.email_address = "sbtu01@payfast.co.za";

            // Transaction Details
            onceOffRequest.m_payment_id = "";
            onceOffRequest.amount = TotalAmount;
            onceOffRequest.item_name = "Hotel reservation payment";
            onceOffRequest.item_description = "HOTEL RESERVATION";

            // BusinessLogic.UpdateRoomsAvailable(roomBooking.RoomId);
            // Transaction Options
            onceOffRequest.email_confirmation = true;
            onceOffRequest.confirmation_address = "sbtu01@payfast.co.za";

            var redirectUrl = $"{this.payFastSettings.ProcessUrl}{onceOffRequest.ToString()}";
            //cartService.EmptyCart();

            return Redirect(redirectUrl);
        }


        public ActionResult TakeOver(int id, string refNo, double TotalPrice)
        {
            var onceOffRequest = new PayFastRequest(this.payFastSettings.PassPhrase);
            //string BillId = Session["billId"].ToString();
            var booking = db.Bookings.Where(d => d.RefNo == refNo).FirstOrDefault();
            var sell = db.Sells.Find(id);

            var wa = db.Wallets.Where(d => d.Email == sell.Email).FirstOrDefault();
            wa.amount += sell.amount;
            wa.pendingSale -= 1;
            wa.soldBookings += 1;

            db.Entry(wa).State = EntityState.Modified;

            var chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            var stringChars = new char[8];
            var random = new Random();

            for (int i = 0; i < stringChars.Length; i++)
            {
                stringChars[i] = chars[random.Next(chars.Length)];
            }

            var finalString = new String(stringChars);

            booking.RefNo = finalString;
            booking.status = "Reservation active and awaiting check in";

            booking.days = sell.numDays;
            sell.isBought = true;

            
            db.Entry(booking).State = EntityState.Modified;
            db.Entry(sell).State = EntityState.Modified;
            db.SaveChanges();


            var callbackUrl = Url.Action("Deposit", "Bookings", new { id = booking.BookingID }, protocol: Request.Url.Scheme);
            MailMessage mm = new MailMessage("Paramounthotel23@gmail.com", booking.email);
            mm.Subject = "RESERVATION TAKE-OVER";
            mm.Body = "Hi " + booking.name + "." +
                      "<br/><br/>You have successfully taken over ther reservation" +
                      "<br/>Please click <a href=\"" + callbackUrl + "\">QR code!<a/> to get your checkin qr code." +
                      "<br/>Your new reservation Ref No: " + booking.RefNo +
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

            TempData["Extend"] = "You have taken over the reservation, please check your emails";

            // Merchant Details
            onceOffRequest.merchant_id = this.payFastSettings.MerchantId;
            onceOffRequest.merchant_key = this.payFastSettings.MerchantKey;
            onceOffRequest.return_url = UrlLink + "/Bookings/CustomerIndex?refno=" + booking.RefNo;
            onceOffRequest.cancel_url = this.payFastSettings.CancelUrl;
            onceOffRequest.notify_url = this.payFastSettings.NotifyUrl;

            // Buyer Details

            onceOffRequest.email_address = "sbtu01@payfast.co.za";
            //onceOffRequest.email_address = "sbtu01@payfast.co.za";

            // Transaction Details
            onceOffRequest.m_payment_id = "";
            onceOffRequest.amount = TotalPrice;
            onceOffRequest.item_name = "Hotel reservation takeOver";
            onceOffRequest.item_description = "HOTEL RESERVATION TAKE OVER";

            // BusinessLogic.UpdateRoomsAvailable(roomBooking.RoomId);
            // Transaction Options
            onceOffRequest.email_confirmation = true;
            onceOffRequest.confirmation_address = "sbtu01@payfast.co.za";

            //cartService.EmptyCart();
            var redirectUrl = $"{this.payFastSettings.ProcessUrl}{onceOffRequest.ToString()}";
            return Redirect(redirectUrl);
        }


        public ActionResult PayRemainder(double TotalPrice, string id)
        {
            var onceOffRequest = new PayFastRequest(this.payFastSettings.PassPhrase);
            //string BillId = Session["billId"].ToString();


            var gameOrder = db.Bookings.Where(b => b.BookingID == id).FirstOrDefault();
            gameOrder.status = "Reservation costs settled";
            gameOrder.paymentState = true;

            double amount = TotalPrice;

            MailMessage mm = new MailMessage("Paramounthotel23@gmail.com", gameOrder.email);
            mm.Subject = "Total remainder payment";
            mm.Body = "Hi " + gameOrder.name + ", Thank you settling your reservation bill." +
                      "<br/><br/>Total bill amount paid : R " + amount +",00"+
                      "<br/><br/>Please visit the reception if you would like to check-out " +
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

            gameOrder.bookingtotal -= TotalPrice;
            db.Entry(gameOrder).State = EntityState.Modified;
            db.SaveChanges();


            double TotalAmount = TotalPrice;

            // Merchant Details
            onceOffRequest.merchant_id = this.payFastSettings.MerchantId;
            onceOffRequest.merchant_key = this.payFastSettings.MerchantKey;
            onceOffRequest.return_url = UrlLink + "/Bookings/Invoice?id=" + gameOrder.BookingID;
            onceOffRequest.cancel_url = this.payFastSettings.CancelUrl;
            onceOffRequest.notify_url = this.payFastSettings.NotifyUrl;

            // Buyer Details

            onceOffRequest.email_address = "sbtu01@payfast.co.za";
            //onceOffRequest.email_address = "sbtu01@payfast.co.za";

            // Transaction Details
            onceOffRequest.m_payment_id = "";
            onceOffRequest.amount = TotalAmount;
            onceOffRequest.item_name = "HOTEL RESERVATION REMAINDING BILL SETTLEMENT";
            onceOffRequest.item_description = "Payment made for the booking reservation at our store";

            // BusinessLogic.UpdateRoomsAvailable(roomBooking.RoomId);
            // Transaction Options
            onceOffRequest.email_confirmation = true;
            onceOffRequest.confirmation_address = "sbtu01@payfast.co.za";

            var redirectUrl = $"{this.payFastSettings.ProcessUrl}{onceOffRequest.ToString()}";
            //cartService.EmptyCart();

            return Redirect(redirectUrl);
        }

        
        public ActionResult Flight(double TotalPrice, int id)
        {
            var onceOffRequest = new PayFastRequest(this.payFastSettings.PassPhrase);
            //string BillId = Session["billId"].ToString();


            var gameOrder = db.Flights.Where(b => b.Id == id).FirstOrDefault();
            double amount = TotalPrice;

            gameOrder.Code = new Random().Next(99999999).ToString();

            BarcodeWriter barcodeWriter = new BarcodeWriter()
            {
                Format = BarcodeFormat.CODE_128
            };
            Image img = barcodeWriter.Write(gameOrder.Code);
            System.Web.UI.WebControls.Image imgBarCode = new System.Web.UI.WebControls.Image();
            using (MemoryStream ms = new MemoryStream())
            {
                img.Save(ms, ImageFormat.Png);
                gameOrder.Barcode = ms.ToArray();
                Convert.ToBase64String(gameOrder.Barcode);
                imgBarCode.ImageUrl = "data:image/png;base64," + Convert.ToBase64String(gameOrder.Barcode);
            }
            gameOrder.isPaid = true;
            db.Entry(gameOrder).State = EntityState.Modified;
            db.SaveChanges();


            double TotalAmount = TotalPrice;

            // Merchant Details
            onceOffRequest.merchant_id = this.payFastSettings.MerchantId;
            onceOffRequest.merchant_key = this.payFastSettings.MerchantKey;
            onceOffRequest.return_url = UrlLink + "/Airlines/Ticket?id=" + gameOrder.Id;
            onceOffRequest.cancel_url = this.payFastSettings.CancelUrl;
            onceOffRequest.notify_url = this.payFastSettings.NotifyUrl;

            // Buyer Details

            onceOffRequest.email_address = "sbtu01@payfast.co.za";
            //onceOffRequest.email_address = "sbtu01@payfast.co.za";

            // Transaction Details
            onceOffRequest.m_payment_id = "";
            onceOffRequest.amount = TotalAmount;
            onceOffRequest.item_name = "Flight Booking Payment";
            onceOffRequest.item_description = "Payment made for the flight booking";

            // BusinessLogic.UpdateRoomsAvailable(roomBooking.RoomId);
            // Transaction Options
            onceOffRequest.email_confirmation = true;
            onceOffRequest.confirmation_address = "sbtu01@payfast.co.za";

            var redirectUrl = $"{this.payFastSettings.ProcessUrl}{onceOffRequest.ToString()}";
            //cartService.EmptyCart();

            return Redirect(redirectUrl);
        }


        public ActionResult AdHoc()
        {
            var adHocRequest = new PayFastRequest(this.payFastSettings.PassPhrase);

            // Merchant Details
            adHocRequest.merchant_id = this.payFastSettings.MerchantId;
            adHocRequest.merchant_key = this.payFastSettings.MerchantKey;
            adHocRequest.return_url = this.payFastSettings.ReturnUrl;
            adHocRequest.cancel_url = this.payFastSettings.CancelUrl;
            adHocRequest.notify_url = this.payFastSettings.NotifyUrl;

            // Buyer Details
            adHocRequest.email_address = "sbtu01@payfast.co.za";

            // Transaction Details
            adHocRequest.m_payment_id = "";
            adHocRequest.amount = 70;
            adHocRequest.item_name = "Adhoc Agreement";
            adHocRequest.item_description = "Some details about the adhoc agreement";

            // Transaction Options
            adHocRequest.email_confirmation = true;
            adHocRequest.confirmation_address = "sbtu01@payfast.co.za";

            // Recurring Billing Details
            adHocRequest.subscription_type = SubscriptionType.AdHoc;

            var redirectUrl = $"{this.payFastSettings.ProcessUrl}{adHocRequest.ToString()}";

            return Redirect(redirectUrl);
        }

        public ActionResult Return()
        {
            return View();
        }

        public ActionResult Cancel()
        {
            return View();
        }

        [HttpPost]
        public async Task<ActionResult> Notify([ModelBinder(typeof(PayFastNotifyModelBinder))] PayFastNotify payFastNotifyViewModel)
        {
            payFastNotifyViewModel.SetPassPhrase(this.payFastSettings.PassPhrase);

            var calculatedSignature = payFastNotifyViewModel.GetCalculatedSignature();

            var isValid = payFastNotifyViewModel.signature == calculatedSignature;

            System.Diagnostics.Debug.WriteLine($"Signature Validation Result: {isValid}");

            // The PayFast Validator is still under developement
            // Its not recommended to rely on this for production use cases
            var payfastValidator = new PayFastValidator(this.payFastSettings, payFastNotifyViewModel, IPAddress.Parse(this.HttpContext.Request.UserHostAddress));

            var merchantIdValidationResult = payfastValidator.ValidateMerchantId();

            System.Diagnostics.Debug.WriteLine($"Merchant Id Validation Result: {merchantIdValidationResult}");

            var ipAddressValidationResult = payfastValidator.ValidateSourceIp();

            System.Diagnostics.Debug.WriteLine($"Ip Address Validation Result: {merchantIdValidationResult}");

            // Currently seems that the data validation only works for successful payments
            if (payFastNotifyViewModel.payment_status == PayFastStatics.CompletePaymentConfirmation)
            {
                var dataValidationResult = await payfastValidator.ValidateData();

                System.Diagnostics.Debug.WriteLine($"Data Validation Result: {dataValidationResult}");
            }

            if (payFastNotifyViewModel.payment_status == PayFastStatics.CancelledPaymentConfirmation)
            {
                System.Diagnostics.Debug.WriteLine($"Subscription was cancelled");
            }

            return new HttpStatusCodeResult(HttpStatusCode.OK);
        }

        public ActionResult Error()
        {
            return View();
        }

        #endregion Methods
    }
}