using Hotel_Management_System__HMS_.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel_Management_System__HMS_.Services
{
    public class RoomService
    {
        //DisplayAllRooms(List<RoomModel>) void — print roomNumber, roomType, pricePerNight, isAvailable for every room.
        public static void DisplayAllRooms(List<RoomModel> rooms)
        {
            foreach(var room in rooms)
            {
                Console.WriteLine($"roomNumber:{room.roomNumber},roomType:{room.roomType},pricePerNight:{room.pricePerNight},isAvailable:{room.isAvailable}");
            }
        }
        //DisplayAvailableRooms(List<RoomModel>) void — print only rooms where isAvailable is true.
        public static void DisplayAvailableRooms(List<RoomModel> rooms)
        {
            foreach (var room in rooms)
            {
                if (room.isAvailable==true)
                {
                    Console.WriteLine($"roomNumber:{room.roomNumber},roomType:{room.roomType},pricePerNight:{room.pricePerNight},floor:{room.floor}");
                }
            }
        }
        //FindRoomByNumber(List<RoomModel>, string roomNumber) RoomModel — return the matching room or null.
        public static RoomModel FindRoomByNumber(List<RoomModel>rooms, string roomNumber)
        {
            foreach (var room in rooms)
            {
                if (room.roomNumber== roomNumber)
                {
                    return room;
                }

            }
            return null;
        }
        //CalculateTotalPrice(RoomModel, int nights) double — return pricePerNight multiplied by nights.
        public static double CalculateTotalPrice(RoomModel room, int nights)
        {
            return room.pricePerNight * nights;
        }
    }
}
