using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace swift.Models
{
    public class RequestViewModel
    {

        

        public List<RequesData> ordersList { get; set; }

        public RequesData SelectedRequest { get; set; }

        public String index { get; set; }

        
        

    }
}