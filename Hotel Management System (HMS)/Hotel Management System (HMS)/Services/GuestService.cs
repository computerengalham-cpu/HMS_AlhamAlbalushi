using Hotel_Management_System__HMS_.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel_Management_System__HMS_.Services
{
    public class GuestService
    {
        //DisplayAllGuests(List<GuestModel>) void — print guestId, fullName, email, phoneNumber for every guest.
        public static void DisplayAllGuests(List<GuestModel> guests)
        {
            foreach (var guest in guests)
            {
                Console.WriteLine($"guestId:{guest.guestId}, fullName:{guest.fullName},email:{guest.email},phoneNumber:{guest.phoneNumber}");
            }
        }

        //FindGuestById(List<GuestModel>, string guestId) GuestModel — loop through the list and return the matching guest, or null if not found.
        public static GuestModel FindGuestById(List<GuestModel> guests, string guestId)
        {
            foreach (var guest in guests)
            {
                if (guest.guestId == guestId)
                { return guest; }
             
            }
            return null;
        }
    }
}



