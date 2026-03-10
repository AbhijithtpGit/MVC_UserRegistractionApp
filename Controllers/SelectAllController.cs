using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MVC_UserRegistractionApp.Models;

namespace MVC_UserRegistractionApp.Controllers
{
    public class SelectAllController : Controller
    {
        MVC_UserRegistractionAppEntities dbobj = new MVC_UserRegistractionAppEntities();
        // GET: SelectAll
        public ActionResult Display_pageload()
        {
            var data = dbobj.sp_SelctAll().ToList();
            ViewBag.userdetails = data;
            return View();
        }
    }
}