using Hotel_Management_System__HMS_.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel_Management_System__HMS_.Services
{
    public class StaffService
    {
       // DisplayAllStaff(List<StaffModel>)void — print staffId, fullName, role, isOnDuty for every staff member.
       public static void DisplayAllStaff(List<StaffModel> staff)
        {
            foreach(var staffs in staff)
            {
                Console.WriteLine($"staffId:{staffs.staffId},fullName:{staffs.fullName},role:{staffs.role},isOnDuty:{staffs.isOnDuty}");
            }
        }
        //FindStaffById(List<StaffModel>, string staffId) StaffModel — return the matching staff or null.
       public static StaffModel FindStaffById(List<StaffModel>staff, string staffId)
        {
            foreach (var staffs in staff)
            {
                if(staffs.staffId== staffId)
                { return staffs; }
                
            }
            return null;
        }
        //ToggleDutyStatus(StaffModel) void — if isOnDuty is true set it to false; if false set it to true. Print the new status.

        public static void ToggleDutyStatus(StaffModel staff)
        {
            if (staff.isOnDuty == true)
            {
                staff.isOnDuty = false;
                Console.WriteLine($"staff{staff.fullName}DutyStatus updated to false");
            }
            else 
            { 
                staff.isOnDuty = true;
                Console.WriteLine($"staff{staff.fullName}DutyStatus updated to true");

            }
        }

    }
}
