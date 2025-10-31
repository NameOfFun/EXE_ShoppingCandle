using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UI_EXE.Models
{
    public class Payment
    {
        public int PaymentID { get; set; }
        public decimal Money { get; set; }
        public string Content { get; set; }
        public string UserId { get; set; }
        public string TypePayment { get; set; }

        // Navigation
        public Users User { get; set; }
    }
}

