using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace UI_EXE.Models
{
    public class Cart
    {
        public int CartID { get; set; }
        public string UserId { get; set; }

        // Navigation
        public Users User { get; set; }
        public ICollection<CartItem> CartItems { get; set; }
    }
}
