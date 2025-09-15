using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace swift.Models
{
    public class AdminList
    {
        public List<AdminComplaintList> Complaints { get; set; }
    }
}