using QLKTX.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace QLKTX.Controllers
{
    public class LoginController : Controller
    {
        QLKTXEntities db = new QLKTXEntities  ();     

        // GET: Login
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult Login(string username, string password)
        {
            var user = db.users
                .FirstOrDefault(u => u.username == username && u.password == password);

            if (user != null)
            {
                Session["user_id"] = user.id;
                Session["username"] = user.username;
                Session["role"] = user.role.ToLower(); // QUAN TRỌNG

                return RedirectToAction("Index", "Home");
            }

            ViewBag.Error = "Sai tài khoản hoặc mật khẩu";
            return View();
        }
        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Index", "Login");
        }
    }
}