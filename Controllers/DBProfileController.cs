using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MVC_UserRegistractionApp.Models;

namespace MVC_UserRegistractionApp.Controllers
{
    public class DBProfileController : Controller
    {
        MVC_UserRegistractionAppEntities dbobj = new MVC_UserRegistractionAppEntities();
        // GET: DBProfile
        public ActionResult profile_Load()
        {
            int id = Convert.ToInt32(Session["uid"]);
            var getdata = dbobj.sp_Profile(id).FirstOrDefault();
            return View(new UserProfile {
                Name=getdata.Name,
                Age=getdata.Age,
                Address=getdata.Address,
                Email=getdata.Email,
                Photo=getdata.Photo
            });
        }
        public ActionResult Profile_Update(UserProfile clsobj)
        {
            int id = Convert.ToInt32(Session["uid"]);
            dbobj.sp_ProfileUpadte(id, clsobj.Age, clsobj.Address);
            var getdata = dbobj.sp_Profile(id).FirstOrDefault();
            return View("profile_Load", new UserProfile
            {
                Name = getdata.Name,
                Age = getdata.Age,
                Address = getdata.Address,
                Email = getdata.Email,
                Photo = getdata.Photo,
                message = "profile update"

            }); ;

        }
    }
}