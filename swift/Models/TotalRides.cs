using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace swift.Models
{
    public class TotalRides
    {
        public int BookingID { get; set; }
        public String CargoDetails { get; set; }
        public String SrcAddress { get; set; }

        public String DesAddress { get; set; }
        public String Receiver { get; set; }
        public String Receiver_Contact { get; set; }
        public DateTime? DateOfBooking { get; set; }
        public int customerId { get; set; }
    }
}