using Hotel_Management_System__HMS_.Models;
using Hotel_Management_System__HMS_.Services;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Net.NetworkInformation;
using System.Reflection;
using System.Runtime.Intrinsics.X86;
using System.Security.Cryptography;
using System.Threading.Channels;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Hotel_Management_System__HMS_
{
    public class Program
    {
        public static void RegisterGuest(HotelContext contxt)
        {
            Console.WriteLine("Enter guestId");
            string guestId = Console.ReadLine();
            Console.WriteLine("Enter fullName");
            string fullName = Console.ReadLine();
            Console.WriteLine("Enter email");
            string email = Console.ReadLine();
            Console.WriteLine("Enter phoneNumber");
            string phoneNumber = Console.ReadLine();
            GuestModel guest = new GuestModel
            {
                guestId = guestId,
                fullName = fullName,
                email = email,
                phoneNumber = phoneNumber,
                guestBookings = new List<BookingModel>()
            };
            contxt.guests.Add(guest);
            Console.WriteLine($"Guest {fullName}has been registered successfully");

            string Subject = "Welcome to Grand Codeline Hotel";
            string Body = "Thank you for registering. We look forward to hosting you!";
            EmailService.SendEmail(guest.email, Subject, Body);
        }
        public static void AddRoom(HotelContext contxt)
        {
            Console.WriteLine("Enter roomNumber");
            string roomNum = Console.ReadLine();
            Console.WriteLine("Enter roomType");
            string type = Console.ReadLine();
            Console.WriteLine("Enter pricePerNight");
            double price = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Enter floor");
            int floor = Convert.ToInt32(Console.ReadLine());
            RoomModel newRoom = new RoomModel()
            {
                roomNumber = roomNum,
                roomType = type,
                pricePerNight = price,
                floor = floor,
                isAvailable = true
            };
            contxt.rooms.Add(newRoom);
            Console.WriteLine($"RoomNumber{roomNum} with type{type} is added successfully");
        }

        public static void DisplayAvailableRooms(HotelContext contxt)
        {
            if (contxt.rooms == null)
            {
                Console.WriteLine("No rooms in system.");
            }
            else
            {
                RoomService.DisplayAvailableRooms(contxt.rooms);
            }
        }
        public static void AddStaff(HotelContext contxt)
        {
            Console.WriteLine("Enter staffId");
            string staffId = Console.ReadLine();
            Console.WriteLine("Enter fullName");
            string name = Console.ReadLine();
            Console.WriteLine("Enter role");
            string role = Console.ReadLine();
            Console.WriteLine("Enter email");
            string email = Console.ReadLine();
            StaffModel newStaff = new StaffModel()
            {
                staffId = staffId,
                fullName = name,
                role = role,
                email = email,
                isOnDuty = true
            };
            contxt.staffs.Add(newStaff);
            Console.WriteLine($"staffname{name} with StaffId{staffId} is added successfully");

        }

        //P-05 DisplayAllStaff(HotelContext context)
        public static void DisplayAllStaff(HotelContext contxt)
        {
            //Call StaffService.DisplayAllStaff passing context.staff.
            StaffService.DisplayAllStaff(contxt.staffs);
        }

        //#P-06 BookRoom(HotelContext context)
        public static void BookRoom(HotelContext contxt)
        {
            //1. Read guestId and roomNumber from console.
            Console.WriteLine("Enter guestId");
            string guestId = Console.ReadLine();
            Console.WriteLine("Enter roomNumber");
            string roomNumber = Console.ReadLine();

            //2. Use GuestService.FindGuestById and RoomService.FindRoomByNumber to locate both entities.
            GuestModel guest = GuestService.FindGuestById(contxt.guests, guestId);
            RoomModel room = RoomService.FindRoomByNumber(contxt.rooms, roomNumber);

            //3. If either is not found,print an appropriate error and return.
            if (guest == null || room == null)
            {
                Console.WriteLine("Error in guest Id or room number");
                return;
            }

            //4. If the room is not available (isAvailable == false), print "Room not available"
            if (room.isAvailable == false)
            {
                Console.WriteLine("Room not available");
                return;
            }
            //5. Read checkInDate, checkOutDate, and numberOfNights (int).
            Console.WriteLine("Enter checkInDate");
            string checkInDate = Console.ReadLine();
            Console.WriteLine("Enter checkOutDate");
            string checkOutDate = Console.ReadLine();
            Console.WriteLine("Enter numberOfNights");
            int numberOfNights = Convert.ToInt32(Console.ReadLine());

            //6. Calculate totalPrice using RoomService.CalculateTotalPrice.
            double totalPrice = RoomService.CalculateTotalPrice(room, numberOfNights);

            //7. Read a bookingId from console.
            Console.WriteLine("Enter bookingId");
            string bookingId = Console.ReadLine();

            //8. Create a BookingModel (status ="Confirmed", empty bookingReviews list) and add it to context.bookings.
            BookingModel newBooking = new BookingModel()
            {
                status = "Confirmed",
                bookingReviews = new List<ReviewModel>()
            };
            contxt.bookings.Add(newBooking);
            //9. Set room.isAvailable = false.
            room.isAvailable = false;

            //10. Add thebooking also to guest.guestBookings.
            guest.guestBookings.Add(newBooking);

            //11. Call EmailService.SendEmail to notify the guest.
            string Subject = "Booking Confirmed";
            string Body = $"Your booking for room {roomNumber} has been confirmed. Total: {totalPrice} OMR";
            EmailService.SendEmail(guest.email, Subject, Body);

        }
        //#P-07 CancelBooking(HotelContext context)
        
         public static void CancelBooking(HotelContext contxt)
        {
            //1. Read bookingId from console.
            Console.WriteLine("Enter booking id");
            string bookingId = Console.ReadLine();

            //2. Use BookingService.FindBookingById to find the booking.
            BookingModel booking = BookingService.FindBookingById(contxt.bookings, bookingId);

            //3. If not found, print error and return.
            if(bookingId==null)
            {
                Console.WriteLine("error in booking id");
                return;
            }

            //4. Call BookingService.CancelBooking. If it returns false, print "Booking already cancelled."
            bool iscancelled = BookingService.CancelBooking(booking);
            if(iscancelled==false)
            {
                Console.WriteLine("Booking already cancelled.");
                return;
            }
            //5. Find the room by roomNumber and set isAvailable = true.
            //room.isAvailable = true;
            RoomModel room = RoomService.FindRoomByNumber(contxt.rooms, booking.roomNumber);
            if(room.isAvailable!=null)
            {  room.isAvailable = true; }

            //6. Find the guest by guestId and send a cancellation email
            GuestModel guest = GuestService.FindGuestById(contxt.guests, booking.guestId);

            string Subject = "Booking Cancelled";
            string Body = $"Your booking {bookingId} has been cancelled.";
            EmailService.SendEmail(guest.email, Subject, Body);
        }

        //#P-08 AddReviewToBooking(HotelContext context)
        public static void AddReviewToBooking(HotelContext contxt)
        {
            //1. Read bookingId from console and find the booking.
            Console.WriteLine("Enter booking id");
            string bId = Console.ReadLine();

            //2.If not found, print error and return.
            if(bId==null)
            {
                Console.WriteLine("Error:booking id not found");
                return;
            }

            //3. If booking.status is not"Completed", print "Reviews can only be added to completed bookings." and return.
            BookingModel booking= BookingService.FindBookingById(contxt.bookings, bId);
            if (booking.status != "Completed")
            {
                Console.WriteLine("Reviews can only be added to completed bookings.");
                return;
            }
            //4. Read reviewId, rating (int,must be 1 - 5 — print error and return if out of range), and comment.
            Console.WriteLine("Enter Review Id");
            string rId = Console.ReadLine();
            Console.WriteLine("Enter rating(must be 1 - 5)");
            int rate = Convert.ToInt32(Console.ReadLine());
            if(rate<1|| rate>5)
            {
                Console.WriteLine("Error:rating must be 1 - 5");
                return;
            }
            Console.WriteLine("Enter comment");
            string rcomment = Console.ReadLine();

            //5. Create a ReviewModel and add it using ReviewService.AddReview.
            ReviewModel newReview = new ReviewModel()
            {
                reviewId = rId,
                rating = rate,
                comment= rcomment,
                bookingId= bId
            };
            ReviewService.AddReview(booking, newReview);
            //6. Also add the review to context.reviews.
            contxt.reviews.Add(newReview);

            //7.Find the guest and send a thank-you email
            GuestModel guest= GuestService.FindGuestById(contxt.guests, booking.guestId);
            if (guest != null)
            {
                string Subject = "Thank You for Your Review";
                string Body = $"We appreciate your feedback!Rating: {rate} / 5";
                EmailService.SendEmail(guest.email, Subject, Body);
            }
            Console.WriteLine("thank-you, your review added successfully");

        }

        //#P-09 ToggleStaffDuty(HotelContext context)
        public static void ToggleStaffDuty(HotelContext contxt)
        {
            //1.Read staffId from console.
            Console.WriteLine("Enter Staff Id");
            string sId = Console.ReadLine();

            //2. Use StaffService.FindStaffById to find the staff member.
            StaffModel staffMember = StaffService.FindStaffById(contxt.staffs, sId);

            //3.If not found, print error and return.
            if(staffMember ==null)
            {
                Console.WriteLine("Error:staff Id not found");
                return;
            }
            //4. Call StaffService.ToggleDutyStatus to flip their duty status.
            StaffService.ToggleDutyStatus(staffMember);
        }

        //#P-10 DisplayGuestBookingHistory(HotelContext context)
        public static void DisplayGuestBookingHistory(HotelContext contxt)
        {
            //1.Read guestId from console.
            Console.WriteLine("Enter Guest Id to show your Booking History");
            string guestId = Console.ReadLine();

            //2.Find the guest using GuestService.FindGuestById.
            GuestModel guest = GuestService.FindGuestById(contxt.guests, guestId);

            //3. If not found, print error and return.
            if(guestId == null)
            {
                Console.WriteLine("Error:Guest Id not found");
                return;
            }
            //4. Loop through guest.guestBookings and print bookingId, roomNumber, status, totalPrice for each.
            foreach(var booking in guest.guestBookings)
            {
                Console.WriteLine($"bookingId:{booking.bookingId},roomNumber:{booking.roomNumber},status:{booking.status},totalPrice:{booking.totalPrice}");
            }
            //5. If the list is empty, print "No booking history for this guest."
            if(guest.guestBookings == null)
            {
                Console.WriteLine("No booking history for this guest.");
            }
        }
        //#P-11 CompleteBooking(HotelContext context)
        public static void CompleteBooking(HotelContext contxt)
        {
            //1.Read bookingId from console.
            Console.WriteLine("Enter bookingId");
            string bookingId = Console.ReadLine();

            //2. Find the booking. If not found, print error and return.
            BookingModel booking = BookingService.FindBookingById(contxt.bookings, bookingId);
            if(booking==null)
            {
                Console.WriteLine("Error:booking not found");
                return;
            }
            //3. Find the associated room using booking.roomNumber.
            RoomModel room = RoomService.FindRoomByNumber(contxt.rooms, booking.roomNumber);

            //4. Call BookingService.CompleteBooking(booking, room). If it returns false, print "Only confirmed bookings can be completed." and return.
            bool isComplete = BookingService.CompleteBooking(booking, room);
            if(isComplete == false)
            {
                Console.WriteLine("Only confirmed bookings can be completed.");
                return;
            }

            //5. Find the guest and send a completion email with a prompt to leave a review.
            GuestModel guest = GuestService.FindGuestById(contxt.guests, booking.guestId);

            string Subject = "Stay Completed — Share Your Experience";
            string Body = "Your stay at Grand Codeline Hotel is complete. Please leave a review!";

            if(guest!=null)
            {
              EmailService.SendEmail(guest.email, Subject, Body);
            }
            Console.WriteLine($"booking {bookingId} has been successfully completed");

        }

            //#P-12 DisplayRoomReviewSummary(HotelContext context) 
            public static void DisplayRoomReviewSummary(HotelContext contxt)
        {
            //1. Read roomNumber from console.
            Console.WriteLine("Enter roomNumber");
            string roomNumber = Console.ReadLine();

            //2. Find the room.If not found, print error and return.
            RoomModel room = RoomService.FindRoomByNumber(contxt.rooms, roomNumber);
            if (room == null)
            {
                Console.WriteLine("Error:room number not found");
                return;
            }

            //3. Loop through context.bookings to find all bookings for this room.
            foreach (var booking in contxt.bookings)
            {
                if (booking.roomNumber == roomNumber)
                {
                    int count = 0;
                    int rating = 0;
                    //4. For each such booking, loop through booking.bookingReviews and collect all ratings.
                    foreach(ReviewModel review in booking.bookingReviews)
                    {
                        count++;
                        rating++;
                        //5. If no reviews exist at all, print "No reviews for this room."
                        if(review==null)
                        { Console.WriteLine("No reviews for this room."); }
                        else
                        {
                            //6. Otherwise print: total number ofreviews and the average rating (sum of ratings divided by count, printed with 2 decimal places using Console.WriteLine("Average: " + avg.ToString("F2"))).
                            double ratingSum =review.rating;
                            Console.WriteLine("Total Reviews"+count);
                            double avgrating=ratingSum/rating;
                            Console.WriteLine("Average: " + avgrating.ToString("F2"));
                            //7. Also print each individual review's rating and comment.
                            Console.WriteLine($"review's rating:{review.rating}and comment:{review.comment}");
                        }

                    }
                }
            }

        }



        //#P-13 FullGuestProfile(HotelContext context)
        public static void FullGuestProfile(HotelContext context)
        {
            //Display a complete guest profile: 1. Read guestId. Find the guest. 2. Print guest details (fullName, email,phoneNumber, nationality).
            Console.WriteLine("enter Guest Id");
            string guestId=Console.ReadLine();

            GuestModel guest = GuestService.FindGuestById(context.guests, guestId);
            Console.WriteLine($"fullName:{guest.fullName},email:{guest.email},phoneNumber:{guest.phoneNumber},nationality:{GuestModel.nationality}");
            //3. Print total number of bookings from guest.guestBookings.
            Console.WriteLine("total number"+ guest.guestBookings.Count);
            //5.Count how many bookings have status "Completed" and print that count as "Completed stays: X".
            int complete = 0;
            int review = 0;
            //4. Loop through guest.guestBookings and for each booking print: bookingId, roomNumber, status, totalPrice, and number of reviews in booking.bookingReviews.
            foreach (var booking in guest.guestBookings)
            {
                review = 0;
                
                foreach(var reviews in booking.bookingReviews)
                {
                    review++;
                }
                Console.WriteLine($"bookingId:{booking.bookingId},roomNumber:{booking.roomNumber},status:{booking.status},totalPrice:{booking.totalPrice},number of reviews:{review}");
                if(booking.status == "Completed")
                { 
                  complete++;
                  
                }
            }
            Console.WriteLine($"Completed stays:{complete}");
            

        }
        static void Main(string[] args)
        {
            
            HotelContext hotelContext = new HotelContext();
            hotelContext.rooms = new List<RoomModel>();
            hotelContext.staffs = new List<StaffModel>();
            hotelContext.bookings = new List<BookingModel>();
            hotelContext.guests = new List<GuestModel>();
            hotelContext.reviews = new List<ReviewModel>();

            bool exit = false;
                 while (exit == false)
            {
                Console.WriteLine("Welcome to the Hotel Management System");
                Console.WriteLine("Choose an option:");
                Console.WriteLine("1. Register Guest");
                Console.WriteLine("2. Add Room");
                Console.WriteLine("3. Display Available Rooms");
                Console.WriteLine("4. BookRoom ");
                Console.WriteLine("5. Cancel Booking");
                Console.WriteLine("6. CompleteBooking");
                Console.WriteLine("7. AddReviewToBooking");
                Console.WriteLine("8. DisplayGuestBookingHistory");
                Console.WriteLine("9. DisplayRoomReviewSummary");
                Console.WriteLine("10. FullGuestProfile");
                Console.WriteLine("11. AddStaff");
                Console.WriteLine("12.DisplayAllStaff");
                Console.WriteLine("13.ToggleStaffDuty");
                Console.WriteLine("0.Exit");

                int option = Convert.ToInt32(Console.ReadLine());

                switch (option)
                {
                    case 1:
                        RegisterGuest(hotelContext);
                        break;

                    case 2:
                        AddRoom(hotelContext);
                        break;


                    case 3: 
                        DisplayAvailableRooms(hotelContext);
                        break;


                    case 4:
                        BookRoom(hotelContext);
                        break;

                    case 5:
                        CancelBooking(hotelContext);
                        break;

                    case 6:
                        CompleteBooking(hotelContext);
                        break;

                    case 7:
                        AddReviewToBooking(hotelContext);
                        break;

                    case 8:
                        DisplayGuestBookingHistory(hotelContext);
                        break;

                    case 9:
                        DisplayRoomReviewSummary(hotelContext);
                        break;

                    case 10:
                        FullGuestProfile(hotelContext);
                        break;

                    case 11:
                        AddStaff(hotelContext);
                        break;

                    case 12:
                        DisplayAllStaff(hotelContext);
                        break;

                    case 13:
                        ToggleStaffDuty(hotelContext);
                        break;

                    case 0:
                        exit = true;
                        break;

                    default:
                        Console.WriteLine("Invalid option.");
                        break;
                }
                Console.WriteLine("press any key to continue...");
                Console.ReadKey();
                Console.Clear();

            }
            
   
           
            
        }
    }
}
