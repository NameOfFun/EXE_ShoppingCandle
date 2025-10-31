using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace UI_EXE.Models
{
    public class Category
    {
        public int CategoryID { get; set; }
        public string CategoryName { get; set; }

        // Quan hệ 1-n: 1 Category có nhiều Product
        public ICollection<Product> Products { get; set; }
    }
}
