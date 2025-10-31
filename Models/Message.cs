using System;
using System.ComponentModel.DataAnnotations;

namespace UI_EXE.Models
{
    public class Message
    {
        public int MessageID { get; set; }
        public string UserId { get; set; }
        public string Image { get; set; }
        public string MessageContent { get; set; }

        // Navigation
        public Users User { get; set; }
    }
}

