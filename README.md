# Booking App (Flights and Hotels)

This is a simple ASP.NET app built with Entity Framework (Code First) for booking flights and hotel rooms.  
Users can book rooms, cancel reservations by getting a refund or selling them to others, and make payments via PayFast.  
The app also has a QR code scanner to verify reservations using the ZXing package.

## Features

- Flight Booking: Enter your departure and destination, search for flights, and manage your bookings.  
- Hotel Booking: Search and book hotel rooms, view availability.  
- Both bookings use Google Maps to help with location searches.  
- Flights are added manually by the admin, and most things like ticket scanning are done manually too.  
- The app scans ticket codes with an in-app feature to check if tickets are valid.  
- Payments are made using PayFast.  
- Reservation cancellation allows for refunds or selling your reservation to others (note: refund payments are not included in flights).  
- QR Code Verification: Scan and validate bookings using ZXing.  
- Entity Framework Code First makes database migrations and updates easy.

## Tech Stack

- Backend: ASP.NET Framework (.NET Framework 4.7.2)  
- ORM: Entity Framework (Code First)  
- Payment Integration: PayFast  
- QR Code Scanning: ZXing.Net  
- Map integration : Google Maps API
- Database: SQL Server  
- UI: Razor Pages / MVC
