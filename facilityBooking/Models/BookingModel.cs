using System.ComponentModel.DataAnnotations;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace facilityBooking.Models
{
    public class BookingModel
    {
        [Key]
        public int BookingID { get; set; }
        public string FacilityDescription { get; set; }
        public string BookingDateFrom { get; set; }
        public string BookingDateTo { get; set; }

        public string BookedBy { get; set; }

        public bool BookingStatus { get; set; }
    }
}
