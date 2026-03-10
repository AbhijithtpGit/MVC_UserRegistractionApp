using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Objects;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MVC_UserRegistractionApp.Models;

namespace MVC_UserRegistractionApp.Controllers
{
    public class DBpasswordChangeController : Controller
    {
        MVC_UserRegistractionAppEntities dbobj = new MVC_UserRegistractionAppEntities();
        // GET: DBpasswordChange
        public ActionResult Password_Load()
        {
            int id = Convert.ToInt32(Session["uid"]);
            var gatdata = dbobj.sp_selectpassword(id).FirstOrDefault();
            return View(new UserPassword
            {
                oldpass = gatdata
            }); 
        }
        public ActionResult Password_Click(UserPassword clsobj)
        {
            if (ModelState.IsValid)
            {
                int id = Convert.ToInt32(Session["uid"]);
                dbobj.sp_changepassword(id, clsobj.newpass);
                clsobj.message = "password chenged";
                return View("Password_Load", clsobj);
            }
            return View("Password_Load", clsobj);
        }
    }
}