using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace swift.Models
{
    public class complaintData
    {
        public int complaintID { get; set; }
        public String complaintRemarks { get; set; }
        public String customerFirstName { get; set; }

        public String customerLastName { get; set; }
        public String customerEmail { get; set; }
        public String customerPhone { get; set; }
        public String complaintStatus { get; set; }
        public String complaintReply { get; set; }
        public DateTime? complaintDateTime { get; set; }
        public int customerId { get; set; }
    }
}