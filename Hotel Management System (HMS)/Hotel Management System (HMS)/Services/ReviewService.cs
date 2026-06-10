using Hotel_Management_System__HMS_.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel_Management_System__HMS_.Services
{
    public class ReviewService
    {
        //AddReview(BookingModel, ReviewModel) void — add the review to booking.bookingReviews.
        public static void AddReview(BookingModel booking, ReviewModel review)
        {
            booking.bookingReviews.Add(review);
        }
        //DisplayReviewsForBooking(BookingModel) void — print each review's rating and comment. If none exist, print "No reviews yet.".
        public static void DisplayReviewsForBooking(BookingModel booking)
        {
            if (booking.bookingReviews == null)
            { Console.WriteLine("No reviews yet."); }
            else
            {
                foreach(ReviewModel review in booking.bookingReviews)
                {
                    Console.WriteLine($"rating:{review.rating},comment:{review.comment}");
                }
            }
        }
    }
}
