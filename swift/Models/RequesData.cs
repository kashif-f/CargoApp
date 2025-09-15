using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace swift.Models
{
    public class RequesData
    {
        public int Booking_Id { get; set; }
        public String srcLocation { get; set; }
        public String vehIcon { get; set; }
        public String destLocation { get; set; }
        public String srcAddress { get; set; }
        public String destAddress { get; set; }
        public DateTime? Date_Of_Booking { get; set; }

        public String ReceiverName { get; set; }
        public String ReceiverNumber { get; set; }

        public String ReceiverEmail { get; set; }
        public String ReceiverAddress { get; set; }
        public String SelectedCargoType { get; set; }
        public String CargoType { get; set; }
        public String VehicleType { get; set; }
        public String estDistance { get; set; }

        public string weight { get; set; }

        public String description { get; set; }

        public int CustomerId { get; set; }
        public String CustomerContact { get; set; }
        public String CustomerName { get; set; }
        public String CustomerEmail { get; set; }
        public int? BookingStatus { get; set; }
        public int? estFare { get; set; }
        public int? DriverID { get; set; }
    }
}