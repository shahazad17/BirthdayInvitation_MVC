using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BirthdayInvitation_MVC.Models
{
    public class GuestResponse
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string ContactNo { get; set; }
        public bool WillAttend { get; set; }
        public bool Veg { get; set; }
    }
}