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
    public class room_typesController : Controller
    {
        QLKTXEntities db = new QLKTXEntities();

        // GET: room_types
        public ActionResult Index()
        {
            return View(db.room_types.ToList());
        }

        // GET: room_types/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            room_types room_types = db.room_types.Find(id);
            if (room_types == null)
            {
                return HttpNotFound();
            }
            return View(room_types);
        }

        // GET: room_types/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: room_types/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "id,type_name,price,max_capacity")] room_types room_types)
        {
            if (ModelState.IsValid)
            {
                db.room_types.Add(room_types);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(room_types);
        }

        // GET: room_types/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            room_types room_types = db.room_types.Find(id);
            if (room_types == null)
            {
                return HttpNotFound();
            }
            return View(room_types);
        }

        // POST: room_types/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "id,type_name,price,max_capacity")] room_types room_types)
        {
            if (ModelState.IsValid)
            {
                db.Entry(room_types).State = System.Data.Entity.EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(room_types);
        }

        // GET: room_types/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            room_types room_types = db.room_types.Find(id);
            if (room_types == null)
            {
                return HttpNotFound();
            }
            return View(room_types);
        }

        // POST: room_types/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            room_types room_types = db.room_types.Find(id);
            db.room_types.Remove(room_types);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
