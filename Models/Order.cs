using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UI_EXE.Models
{
    public class Order
    {
        public int OrderID { get; set; }
        public string UserId { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime OrderDate { get; set; }
        public string Address { get; set; }
        public string Status { get; set; }

        // Navigation
        public Users User { get; set; }
        public ICollection<OrderDetail> OrderDetails { get; set; }
    }
}
