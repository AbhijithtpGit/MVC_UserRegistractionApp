using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MVC_UserRegistractionApp.Models;

namespace MVC_UserRegistractionApp.Controllers
{
    public class DBInsertController : Controller
    {
        MVC_UserRegistractionAppEntities dbobj = new MVC_UserRegistractionAppEntities();
        // GET: DBInsert
        public ActionResult Insert_Pageload()
        {
            // State 
            List<StateClass> Stlist = new List<StateClass>
            {
                new StateClass{StateId=1,StateName="kerala"},
                new StateClass{StateId=2,StateName="Tamilnadu"}
            };
            ViewBag.Selstate = new SelectList(Stlist, "StateId", "StateName");

            // checkbox
            UserInsert user = new UserInsert();
            user.Myqulification = GetDataList();
            return View(user);
        }

        public List<CheckBoxList> GetDataList()
        {
            List<CheckBoxList> Cheklist = new List<CheckBoxList>
            {
                new CheckBoxList{Value="SSLC",Text="SSLC",Ischecked=true},
                new CheckBoxList{Value="PLUSE TWO",Text="PLUSE TWO",Ischecked=false},
                new CheckBoxList{Value="BCA",Text="BCA",Ischecked=false},
                new CheckBoxList{Value="MCA",Text="MCA",Ischecked=false}
            };
            return Cheklist;
        }
        public ActionResult Insert_Click(UserInsert clsobj,HttpPostedFileBase file,FormCollection form)
        {
            if (ModelState.IsValid)
            {
                if (file.ContentLength > 0)
                {
                    string fname = Path.GetFileName(file.FileName);
                    var s = Server.MapPath("~/PHS");
                    string pa = Path.Combine(s, fname);
                    file.SaveAs(pa);
                    var fullpath = Path.Combine("~\\PHS", fname);
                    clsobj.Photo = fullpath;

                }
                List<StateClass> Stlist = new List<StateClass>
            {
                new StateClass{StateId=1,StateName="kerala"},
                new StateClass{StateId=2,StateName="Tamilnadu"}
            };
                ViewBag.Selstate = new SelectList(Stlist, "StateId", "StateName");
                clsobj.Myqulification = GetDataList();

                int selectedid = Convert.ToInt32(form["ddlstate"]);
                StateClass selectitem = Stlist.FirstOrDefault(e => e.StateId == selectedid);
                clsobj.StateId = selectitem.StateId;
                clsobj.StateName = selectitem.StateName;

                var quid = string.Join(",", clsobj.selectedQual);
                clsobj.Qulification = quid;
                dbobj.sp_Insert(clsobj.Name, clsobj.Age, clsobj.Address, clsobj.Email, clsobj.Photo, clsobj.Gender, clsobj.StateName, clsobj.Qulification, clsobj.Username, clsobj.Password);
                clsobj.Message = "succfully inserted";
                return View("Insert_Pageload",clsobj);
            }
            else
            {
                List<StateClass> Stlist = new List<StateClass>
            {
                new StateClass{StateId=1,StateName="kerala"},
                new StateClass{StateId=2,StateName="Tamilnadu"}
            };
                ViewBag.Selstate = new SelectList(Stlist, "StateId", "StateName");
                clsobj.Myqulification = GetDataList();
                return View("Insert_Pageload", clsobj);
            }
           
        }
    }
}