using Hotel_Management_System__HMS_.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Hotel_Management_System__HMS_.Services
{
    public class BookingService
    {
        // DisplayAllBookings(List<Booki ngModel>) void — print all fields of every booking
        public static void DisplayAllBookings(List<BookingModel> bookings)
        {
            foreach (var booking in bookings)
            {
                Console.WriteLine($"bookingId:{booking.bookingId},guestId:{booking.guestId},roomNumber:{booking.roomNumber},checkInDate:{booking.checkInDate},checkOutDate:{booking.checkOutDate},totalPrice:{booking.totalPrice},status:{booking.status}");
            }

        }

        //FindBookingById(List<BookingModel>, string bookingId)BookingModel — return the matching booking or null.
        public static BookingModel FindBookingById(List<BookingModel>bookings, string bookingId)
        {
            foreach (var booking in bookings)
            {
                if (booking.bookingId==bookingId)
                {
                    return booking;
                }

            }
            return null;
        }


        //CancelBooking(BookingModel) bool — set status to "Cancelled" and return true. Return false if booking is already cancelled.
        public static bool CancelBooking(BookingModel booking)
        {
            if(booking.status != "Cancelled")
            {
                booking.status = "Cancelled";
                return true; }

            
            return false;
        }
        //CompleteBooking(BookingModel)bool — set status to "Completed" and set the linked room's isAvailable back to true. Accept the RoomModel as a second parameter. Return false if status is not "Confirmed".
        public static bool CompleteBooking(BookingModel booking, RoomModel room)
        {
            if(booking.status!= "Confirmed")
            {  return false; }
            booking.status = "Completed";
            room.isAvailable = true;
            return true;
        }

    }
}
