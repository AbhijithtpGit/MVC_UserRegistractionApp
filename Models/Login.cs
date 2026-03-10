using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MVC_UserRegistractionApp.Models
{
    public class Login
    {
        [Required(ErrorMessage ="enter the Username")]
        public string Username { get; set; }
        public string Password { get; set; }
        public string Message { get; set; }
    }
}