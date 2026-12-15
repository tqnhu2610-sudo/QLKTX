using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace QLKTX.Controllers
{
    public class BaseController : Controller
    {
        protected bool IsAdmin()
        {
            return Session["role"] != null && Session["role"].ToString().ToLower() == "admin";
        }

        protected bool IsStaff()
        {
            return Session["role"] != null && Session["role"].ToString().ToLower() == "staff";
        }

        protected bool IsStudent()
        {
            return Session["role"] != null && Session["role"].ToString().ToLower() == "student";
        }
    }
}