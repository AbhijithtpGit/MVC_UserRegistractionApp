using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Objects;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MVC_UserRegistractionApp.Models;

namespace MVC_UserRegistractionApp.Controllers
{
    public class DBLoginController : Controller
    {
        MVC_UserRegistractionAppEntities dbobj = new MVC_UserRegistractionAppEntities();
        // GET: DBLogin
        public ActionResult Login_Pageload()
        {
            return View();
        }
        public ActionResult Login_Click(Login clsobj)
        {
            if (ModelState.IsValid)
            {
                ObjectParameter op = new ObjectParameter("status", typeof(int));
                dbobj.sp_Login(clsobj.Username, clsobj.Password, op);
                int val = Convert.ToInt32(op.Value);
                if (val == 1)
                {
                    int uid = Convert.ToInt32(dbobj.sp_GatId(clsobj.Username, clsobj.Password).First());
                    Session["uid"] = uid;
                    return RedirectToAction("Home");
                }
                else
                {
                    ModelState.Clear();
                    clsobj.Message = "invalid login";
                    return View("Login_Pageload", clsobj);
                }
            }
           
            return View("Login_Pageload", clsobj);
        }
        public ActionResult Home()
        {
            return View();
        }
    }
}