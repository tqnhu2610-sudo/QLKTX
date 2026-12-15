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
    public class facilitiesController : Controller
    {
        QLKTXEntities db = new QLKTXEntities();

        // GET: facilities
        public ActionResult Index()
        {
            var facilities = db.facilities.Include(f => f.rooms);
            return View(facilities.ToList());
        }

        // GET: facilities/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            facilities facilities = db.facilities.Find(id);
            if (facilities == null)
            {
                return HttpNotFound();
            }
            return View(facilities);
        }

        // GET: facilities/Create
        public ActionResult Create()
        {
            ViewBag.room_id = new SelectList(db.rooms, "id", "room_number");
            return View();
        }

        // POST: facilities/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "id,room_id,item_name,quantity,condition_status")] facilities facilities)
        {
            if (ModelState.IsValid)
            {
                db.facilities.Add(facilities);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.room_id = new SelectList(db.rooms, "id", "room_number", facilities.room_id);
            return View(facilities);
        }

        // GET: facilities/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            facilities facilities = db.facilities.Find(id);
            if (facilities == null)
            {
                return HttpNotFound();
            }
            ViewBag.room_id = new SelectList(db.rooms, "id", "room_number", facilities.room_id);
            return View(facilities);
        }

        // POST: facilities/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "id,room_id,item_name,quantity,condition_status")] facilities facilities)
        {
            if (ModelState.IsValid)
            {
                db.Entry(facilities).State = System.Data.Entity.EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.room_id = new SelectList(db.rooms, "id", "room_number", facilities.room_id);
            return View(facilities);
        }

        // GET: facilities/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            facilities facilities = db.facilities.Find(id);
            if (facilities == null)
            {
                return HttpNotFound();
            }
            return View(facilities);
        }

        // POST: facilities/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            facilities facilities = db.facilities.Find(id);
            db.facilities.Remove(facilities);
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
