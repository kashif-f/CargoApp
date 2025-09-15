using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace swift.Models
{
    public class AdminComplaintList
    {
        public int complaintID { get; set; }
        public String First_Name { get; set; }
        public String Last_Name { get; set; }

        public String CustomerEmail { get; set; }
        public String Complaint { get; set; }
        public DateTime? complaintDateTime { get; set; }
        public String complaintStatus { get; set; }
        public String customerPhone { get; set; }

    }
}