using System;
using System.ComponentModel.DataAnnotations;

namespace UI_EXE.Models
{
    public class Shipping
    {
        public int ShippingID { get; set; }
        public string UserId { get; set; } // Shipper
        public int OrderID { get; set; }
        public string ShippingStatus { get; set; }
        public DateTime? DeliveryDate { get; set; }

        // Navigation
        public Users User { get; set; }
        public Order Order { get; set; }
    }
}

