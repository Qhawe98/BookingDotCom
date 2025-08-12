using System.Data.Entity;
using System.Security.Claims;
using System.Threading.Tasks;
using BookingDotCom.Models.HotelDetails;
using BookingDotCom.Models.MyBill;
using BookingDotCom.Models.Users;
using BookingDotCom.Models.VirtualWallet;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;

namespace BookingDotCom.Models
{
    // You can add profile data for the user by adding more properties to your ApplicationUser class, please visit https://go.microsoft.com/fwlink/?LinkID=317594 to learn more.
    public class ApplicationUser : IdentityUser
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string ContactNo { get; set; }
        public bool ConfirmedEmail { get; set; }
        public async Task<ClaimsIdentity> GenerateUserIdentityAsync(UserManager<ApplicationUser> manager)
        {
            // Note the authenticationType must match the one defined in CookieAuthenticationOptions.AuthenticationType
            var userIdentity = await manager.CreateIdentityAsync(this, DefaultAuthenticationTypes.ApplicationCookie);
            // Add custom user claims here
            return userIdentity;
        }
    }

    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext()
            : base("DefaultConnection", throwIfV1Schema: false)
        {
        }

        //HotelAndRooms
        public DbSet<RoomType> RoomTypes { get; set; }
        public DbSet<Room> Rooms { get; set; }
        public DbSet<Hotel> Hotels { get; set; }
        public System.Data.Entity.DbSet<BookingDotCom.Models.Reservations.Booking> Bookings { get; set; }
        public System.Data.Entity.DbSet<BookingDotCom.Models.Reservations.Cancel> Cancels { get; set; }

        public DbSet<Customer> Customers { get; set; }
        public DbSet<Assistant> Assistants { get; set; }

        //Bill
        public DbSet<Bill> Bills { get; set; }
        public DbSet<ReserveBill> ReserveBills { get; set; }
        public DbSet<Wallet> Wallets { get; set; }
        public DbSet<Sell> Sells { get; set; }

        public static ApplicationDbContext Create()
        {
            return new ApplicationDbContext();
        }

		public System.Data.Entity.DbSet<BookingDotCom.Models.Flights.Airline> Airlines { get; set; }
		public System.Data.Entity.DbSet<BookingDotCom.Models.Flights.Airport> Airports { get; set; }
		public System.Data.Entity.DbSet<BookingDotCom.Models.Flights.Flight> Flights { get; set; }

		public System.Data.Entity.DbSet<BookingDotCom.Models.Flights.BookFlight> BookFlights { get; set; }
	}
}