using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MVC_UserRegistractionApp.Models
{
    public class UserInsert
    {
        [Required(ErrorMessage ="Enter the Name")]
        public string Name { get; set; }
        [Range(10,100,ErrorMessage ="Enter the Age")]
        public int Age { get; set; }
        [Required(ErrorMessage ="Enter the Address")]
        public string Address { get; set; }
        [EmailAddress(ErrorMessage ="Enter valid Email Address")]
        public string Email { get; set; }
        public string Photo { get; set; }
        public string Gender { get; set; }
        public string Qulification { get; set; }
        [Required(ErrorMessage ="Enter the UserName")]
        public string Username { get; set; }
        public string Password { get; set; }
        [Compare("Password",ErrorMessage ="password mismatch")]
        public string Cpassword { get; set; }
        public string Message { get; set; }

        public int StateId { get; set; }
        public string StateName { get; set; }

        public List<CheckBoxList>Myqulification { get; set; }
        public string[] selectedQual { get; set; }
    }
    public class StateClass
    {
        public int StateId { get; set; }
        public string StateName { get; set; }
    }

    public class CheckBoxList
    {
        public string Text { get; set; }
        public string Value { get; set; }
        public bool Ischecked { get; set; }
    }
}