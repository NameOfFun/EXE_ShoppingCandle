using System;
using System.ComponentModel.DataAnnotations;

namespace UI_EXE.Models
{
    public class Notification
    {
        public int NotificationID { get; set; }
        public string UserId { get; set; }
        public string Message { get; set; }
        public string Status { get; set; }

        // Navigation
        public Users User { get; set; }
    }
}
