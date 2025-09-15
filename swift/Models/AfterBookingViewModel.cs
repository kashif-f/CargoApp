using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace swift.Models
{
    public class AfterBookingViewModel
    {
        public String Booking_ID {get;set;}
        public String Driver_ID { get; set; }
        public String srcLocation { get; set; }
        public String destLocation { get; set; }
        public String driverLocation { get; set; }
        public String DriverName { get; set; }
        public String DriverPhone { get; set; }
        public String DriverEmail { get; set; }
        public String ReceiverName { get; set; }
        public String ReceiverContact { get; set; }
        public String ReceiverAddress { get; set; }
        public String CargoType { get; set; }
        public String CargoDescription { get; set; }
        public String RideStatus { get; set; }
        public String estDistance { get; set; }
        public String estFare { get; set; }
    }
}