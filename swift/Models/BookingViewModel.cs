using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace swift.Models
{
    public class BookingViewModel
    {
        [Required]
        [DataType(DataType.Text)]
        [Display(Name = "destAddress")]
        public string destAddress { get; set; }

        [Required]
        [DataType(DataType.Text)]
        [Display(Name = "srcAddress")]
        public string srcAddress { get; set; }


        [Display(Name = "srcLocation")]
        public string srcLocation { get; set; }
        
        [Display(Name = "destLocation")]
        public string destLocation { get; set; }

        public IEnumerable<SelectListItem> CargoType { get; set; }
        public String SelectedCargoType { get; set; }

        [Required]
        [DataType(DataType.Text)]
        [Display(Name = "weight")]
        public string weight { get; set; }
        
        [Required]
        [DataType(DataType.MultilineText)]
        [Display(Name = "descrition")]
        public string description { get; set; }

        [Display(Name = "SelectedType")]
        public string SelectedType { get; set; }
        public List<Vechicles_Type> vehicleType { get; set; }
        public String SelectedVehicleType { get; set; }
        public String estFare { get; set; }
        public String estDistance { get; set; }
        public String estTime { get; set; }



        [Required]
        [DataType(DataType.Text)]
        [Display(Name = "ReceiverName")]
        public String ReceiverName { get; set; }
        [Required]
        [DataType(DataType.Text)]
        [Display(Name = "ReceiverNumber")]
        public String ReceiverNumber { get; set; }
        
        [DataType(DataType.Text)]
        [Display(Name = "ReceiverEmail")]
        public String ReceiverEmail { get; set; }
        
        [DataType(DataType.Text)]
        [Display(Name = "ReceiverAddress")]
        public String ReceiverAddress { get; set; } 

    }
}