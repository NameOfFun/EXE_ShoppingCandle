using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UI_EXE.Models
{
    public class CartItem
    {
        [Key]
        public int CartItemID { get; set; }
        [ForeignKey(nameof(Cart))]
        public int CartID { get; set; }
        [ForeignKey(nameof(Product))]
        public int ProductID { get; set; }
        public int Quantity { get; set; }

        // Navigation
        public Cart Cart { get; set; }
        public Product Product { get; set; }
    }
}

