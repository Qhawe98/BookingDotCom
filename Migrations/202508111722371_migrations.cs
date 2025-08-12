namespace BookingDotCom.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class migrations : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Airlines",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(),
                        Code = c.String(maxLength: 3),
                        City = c.String(),
                        Country = c.String(),
                        TimeZone = c.String(),
                        Picture = c.Binary(),
                        PriceFirstClass = c.Double(nullable: false),
                        PriceEconomy = c.Double(nullable: false),
                        IsInternational = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Airports",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(),
                        City = c.String(),
                        Country = c.String(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Assistants",
                c => new
                    {
                        AssistantID = c.Int(nullable: false, identity: true),
                        FirstName = c.String(nullable: false, maxLength: 60),
                        LastName = c.String(nullable: false, maxLength: 60),
                        Email = c.String(nullable: false),
                        Gender = c.String(),
                        ContactNo = c.String(nullable: false),
                        Password = c.String(maxLength: 100),
                        ConfirmPassword = c.String(),
                        AssistantImage = c.Binary(),
                        DriverStatus = c.String(),
                        Id = c.String(maxLength: 128),
                    })
                .PrimaryKey(t => t.AssistantID)
                .ForeignKey("dbo.AspNetUsers", t => t.Id)
                .Index(t => t.Id);
            
            CreateTable(
                "dbo.AspNetUsers",
                c => new
                    {
                        Id = c.String(nullable: false, maxLength: 128),
                        FirstName = c.String(),
                        LastName = c.String(),
                        ContactNo = c.String(),
                        ConfirmedEmail = c.Boolean(nullable: false),
                        Email = c.String(maxLength: 256),
                        EmailConfirmed = c.Boolean(nullable: false),
                        PasswordHash = c.String(),
                        SecurityStamp = c.String(),
                        PhoneNumber = c.String(),
                        PhoneNumberConfirmed = c.Boolean(nullable: false),
                        TwoFactorEnabled = c.Boolean(nullable: false),
                        LockoutEndDateUtc = c.DateTime(),
                        LockoutEnabled = c.Boolean(nullable: false),
                        AccessFailedCount = c.Int(nullable: false),
                        UserName = c.String(nullable: false, maxLength: 256),
                    })
                .PrimaryKey(t => t.Id)
                .Index(t => t.UserName, unique: true, name: "UserNameIndex");
            
            CreateTable(
                "dbo.AspNetUserClaims",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        UserId = c.String(nullable: false, maxLength: 128),
                        ClaimType = c.String(),
                        ClaimValue = c.String(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.UserId, cascadeDelete: true)
                .Index(t => t.UserId);
            
            CreateTable(
                "dbo.AspNetUserLogins",
                c => new
                    {
                        LoginProvider = c.String(nullable: false, maxLength: 128),
                        ProviderKey = c.String(nullable: false, maxLength: 128),
                        UserId = c.String(nullable: false, maxLength: 128),
                    })
                .PrimaryKey(t => new { t.LoginProvider, t.ProviderKey, t.UserId })
                .ForeignKey("dbo.AspNetUsers", t => t.UserId, cascadeDelete: true)
                .Index(t => t.UserId);
            
            CreateTable(
                "dbo.AspNetUserRoles",
                c => new
                    {
                        UserId = c.String(nullable: false, maxLength: 128),
                        RoleId = c.String(nullable: false, maxLength: 128),
                    })
                .PrimaryKey(t => new { t.UserId, t.RoleId })
                .ForeignKey("dbo.AspNetUsers", t => t.UserId, cascadeDelete: true)
                .ForeignKey("dbo.AspNetRoles", t => t.RoleId, cascadeDelete: true)
                .Index(t => t.UserId)
                .Index(t => t.RoleId);
            
            CreateTable(
                "dbo.Bills",
                c => new
                    {
                        billID = c.String(nullable: false, maxLength: 128),
                        bookingID = c.String(),
                        RegNo = c.String(),
                        Email = c.String(),
                        Name = c.String(),
                        Surname = c.String(),
                        BillCode = c.String(),
                        bookingtotal = c.Double(nullable: false),
                        TotalAmount = c.Double(nullable: false),
                        Status = c.String(),
                    })
                .PrimaryKey(t => t.billID);
            
            CreateTable(
                "dbo.BookFlights",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        PassengerName = c.String(),
                        PassengerSurname = c.String(),
                        PassengerEmail = c.String(),
                        routeID = c.Int(nullable: false),
                        DepartureDate = c.String(),
                        NumberOfPassengers = c.Int(nullable: false),
                        TotalPrice = c.Decimal(nullable: false, precision: 18, scale: 2),
                        BookingReference = c.String(),
                        IsConfirmed = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Bookings",
                c => new
                    {
                        BookingID = c.String(nullable: false, maxLength: 128),
                        typeID = c.Int(nullable: false),
                        RefNo = c.String(),
                        name = c.String(),
                        surname = c.String(),
                        email = c.String(),
                        type = c.String(),
                        Price = c.Double(nullable: false),
                        Picture = c.Binary(),
                        total = c.Double(nullable: false),
                        totalcost = c.Double(nullable: false),
                        deposit = c.Double(nullable: false),
                        bookingtotal = c.Double(nullable: false),
                        tax = c.Double(nullable: false),
                        CheckInDate = c.DateTime(nullable: false),
                        CheckOutDate = c.DateTime(nullable: false),
                        CheckOutD = c.String(),
                        check_InDate = c.String(),
                        CheckedIn = c.Boolean(nullable: false),
                        check_OutDate = c.String(),
                        CheckedOut = c.Boolean(nullable: false),
                        days = c.Int(nullable: false),
                        status = c.String(),
                        CheckIntatus = c.String(),
                        CheckinRefNo = c.String(),
                        DepositDate = c.String(),
                        depositState = c.Boolean(nullable: false),
                        paymentState = c.Boolean(nullable: false),
                        RoomID = c.Int(nullable: false),
                        Room = c.String(),
                        RoomKey = c.String(),
                        RoomFloor = c.String(),
                        isCheckinConfirmed = c.Boolean(nullable: false),
                        isTnCsAccepted = c.Boolean(nullable: false),
                        isExtended = c.Boolean(nullable: false),
                        extDays = c.Int(nullable: false),
                        extDate = c.String(),
                        extCost = c.Double(nullable: false),
                        signature = c.String(),
                        QRCodeImage = c.Binary(),
                        Booking_BookingID = c.String(maxLength: 128),
                        ReserveBill_billID = c.String(maxLength: 128),
                    })
                .PrimaryKey(t => t.BookingID)
                .ForeignKey("dbo.Bookings", t => t.Booking_BookingID)
                .ForeignKey("dbo.ReserveBills", t => t.ReserveBill_billID)
                .Index(t => t.Booking_BookingID)
                .Index(t => t.ReserveBill_billID);
            
            CreateTable(
                "dbo.Cancels",
                c => new
                    {
                        cancelID = c.Int(nullable: false, identity: true),
                        name = c.String(),
                        surname = c.String(),
                        email = c.String(),
                        contact = c.String(),
                        RefNo = c.String(),
                        refundOpt = c.String(),
                        reason = c.String(),
                        otherReason = c.String(),
                        status = c.String(),
                    })
                .PrimaryKey(t => t.cancelID);
            
            CreateTable(
                "dbo.Customers",
                c => new
                    {
                        CustomerID = c.String(nullable: false, maxLength: 128),
                        FirstName = c.String(maxLength: 60),
                        LastName = c.String(maxLength: 60),
                        Email = c.String(),
                        Gender = c.String(),
                        Address = c.String(),
                        RentalCount = c.Int(nullable: false),
                        ContactNo = c.String(nullable: false),
                        Password = c.String(maxLength: 100),
                        ConfirmPassword = c.String(),
                        Id = c.String(maxLength: 128),
                    })
                .PrimaryKey(t => t.CustomerID)
                .ForeignKey("dbo.AspNetUsers", t => t.Id)
                .Index(t => t.Id);
            
            CreateTable(
                "dbo.Flights",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        AirlineId = c.Int(nullable: false),
                        AirportId = c.Int(nullable: false),
                        PricePerSeat = c.Double(nullable: false),
                        Name = c.String(),
                        Email = c.String(),
                        seat = c.String(),
                        time = c.String(),
                        date = c.String(),
                        departure = c.String(),
                        destination = c.String(),
                        isPaid = c.Boolean(nullable: false),
                        Code = c.String(),
                        Barcode = c.Binary(),
                        isBoarded = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Hotels",
                c => new
                    {
                        hotelID = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false),
                        ContactNo = c.String(nullable: false),
                        Address = c.String(nullable: false),
                        City = c.String(nullable: false),
                        hotelImage = c.Binary(),
                    })
                .PrimaryKey(t => t.hotelID);
            
            CreateTable(
                "dbo.ReserveBills",
                c => new
                    {
                        billID = c.String(nullable: false, maxLength: 128),
                        bookingID = c.String(),
                        RegNo = c.String(),
                        Email = c.String(),
                        Name = c.String(),
                        Surname = c.String(),
                        BillCode = c.String(),
                        bookingtotal = c.Double(nullable: false),
                        bookingExtend = c.Double(nullable: false),
                        TotalAmount = c.Double(nullable: false),
                        Status = c.String(),
                    })
                .PrimaryKey(t => t.billID);
            
            CreateTable(
                "dbo.AspNetRoles",
                c => new
                    {
                        Id = c.String(nullable: false, maxLength: 128),
                        Name = c.String(nullable: false, maxLength: 256),
                    })
                .PrimaryKey(t => t.Id)
                .Index(t => t.Name, unique: true, name: "RoleNameIndex");
            
            CreateTable(
                "dbo.Rooms",
                c => new
                    {
                        roomID = c.Int(nullable: false, identity: true),
                        hotelId = c.Int(nullable: false),
                        typeId = c.Int(nullable: false),
                        type = c.String(),
                        RoomNo = c.String(),
                        RoomKey = c.String(),
                        RoomFloor = c.String(),
                        status = c.String(),
                    })
                .PrimaryKey(t => t.roomID);
            
            CreateTable(
                "dbo.RoomTypes",
                c => new
                    {
                        typeID = c.Int(nullable: false, identity: true),
                        hotelId = c.Int(nullable: false),
                        type = c.String(nullable: false),
                        peopleNo = c.Int(nullable: false),
                        Price = c.Double(nullable: false),
                        Description = c.String(nullable: false),
                        typeFloor = c.String(nullable: false, maxLength: 2),
                        Picture = c.Binary(),
                    })
                .PrimaryKey(t => t.typeID);
            
            CreateTable(
                "dbo.Sells",
                c => new
                    {
                        sellID = c.Int(nullable: false, identity: true),
                        Email = c.String(),
                        Name = c.String(),
                        Surname = c.String(),
                        isBought = c.Boolean(nullable: false),
                        reason = c.String(),
                        RefNo = c.String(),
                        numDays = c.Int(nullable: false),
                        amount = c.Double(nullable: false),
                        startDate = c.DateTime(nullable: false),
                        type = c.String(),
                    })
                .PrimaryKey(t => t.sellID);
            
            CreateTable(
                "dbo.Wallets",
                c => new
                    {
                        walletID = c.Int(nullable: false, identity: true),
                        Email = c.String(),
                        Name = c.String(),
                        Surname = c.String(),
                        amount = c.Double(nullable: false),
                        boughtBookings = c.Int(nullable: false),
                        soldBookings = c.Int(nullable: false),
                        laundries = c.Int(nullable: false),
                        pendingSale = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.walletID);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.AspNetUserRoles", "RoleId", "dbo.AspNetRoles");
            DropForeignKey("dbo.Bookings", "ReserveBill_billID", "dbo.ReserveBills");
            DropForeignKey("dbo.Customers", "Id", "dbo.AspNetUsers");
            DropForeignKey("dbo.Bookings", "Booking_BookingID", "dbo.Bookings");
            DropForeignKey("dbo.Assistants", "Id", "dbo.AspNetUsers");
            DropForeignKey("dbo.AspNetUserRoles", "UserId", "dbo.AspNetUsers");
            DropForeignKey("dbo.AspNetUserLogins", "UserId", "dbo.AspNetUsers");
            DropForeignKey("dbo.AspNetUserClaims", "UserId", "dbo.AspNetUsers");
            DropIndex("dbo.AspNetRoles", "RoleNameIndex");
            DropIndex("dbo.Customers", new[] { "Id" });
            DropIndex("dbo.Bookings", new[] { "ReserveBill_billID" });
            DropIndex("dbo.Bookings", new[] { "Booking_BookingID" });
            DropIndex("dbo.AspNetUserRoles", new[] { "RoleId" });
            DropIndex("dbo.AspNetUserRoles", new[] { "UserId" });
            DropIndex("dbo.AspNetUserLogins", new[] { "UserId" });
            DropIndex("dbo.AspNetUserClaims", new[] { "UserId" });
            DropIndex("dbo.AspNetUsers", "UserNameIndex");
            DropIndex("dbo.Assistants", new[] { "Id" });
            DropTable("dbo.Wallets");
            DropTable("dbo.Sells");
            DropTable("dbo.RoomTypes");
            DropTable("dbo.Rooms");
            DropTable("dbo.AspNetRoles");
            DropTable("dbo.ReserveBills");
            DropTable("dbo.Hotels");
            DropTable("dbo.Flights");
            DropTable("dbo.Customers");
            DropTable("dbo.Cancels");
            DropTable("dbo.Bookings");
            DropTable("dbo.BookFlights");
            DropTable("dbo.Bills");
            DropTable("dbo.AspNetUserRoles");
            DropTable("dbo.AspNetUserLogins");
            DropTable("dbo.AspNetUserClaims");
            DropTable("dbo.AspNetUsers");
            DropTable("dbo.Assistants");
            DropTable("dbo.Airports");
            DropTable("dbo.Airlines");
        }
    }
}
