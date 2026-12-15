using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using QLKTX.Models;

namespace QLKTX.Controllers
{
    public class notificationsController : BaseController
    {
        QLKTXEntities db = new QLKTXEntities();

        // DANH SÁCH
        public ActionResult Index()
        {
            var data = db.notifications.OrderByDescending(n => n.created_at).ToList();
            return View(data);
        }

        // CREATE (GET)
        public ActionResult Create()
        {
            if (!(IsAdmin() || IsStaff()))
                return RedirectToAction("Index");

            return View();
        }

        // CREATE (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(notifications n)
        {
            if (!(IsAdmin() || IsStaff()))
                return RedirectToAction("Index");

            if (ModelState.IsValid)
            {
                n.created_at = DateTime.Now;
                n.created_by = (int)Session["user_id"];

                db.notifications.Add(n);
                db.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(n);
        }

        // DETAILS (xem chi tiết)
        public ActionResult Details(int id)
        {
            var n = db.notifications.Find(id);
            return View(n);
        }
    }
}
