using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MVC_UserRegistractionApp.Models
{
    public class UserPassword
    {
       
        public string oldpass { get; set; }
        [Required(ErrorMessage = "enter the old password")]
        public string newpass { get; set; }
        [Compare("oldpass", ErrorMessage = "password mitchmatch")]
        public string confirmpass { get; set; }
        public string message { get; set; }

    }
}