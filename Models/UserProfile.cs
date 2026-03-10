using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MVC_UserRegistractionApp.Models
{
    public class UserProfile
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public string Address { get; set; }
        public string Email { get; set; }
        public string Photo { get; set; }
        public string message { get; set; }
    }
}