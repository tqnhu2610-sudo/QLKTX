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
    public class contractsController : BaseController
    {
        QLKTXEntities  db = new QLKTXEntities();

        // GET: contracts
        public ActionResult Index()
        {
            var contracts = db.contracts
                .Include(c => c.students)
                .Include(c => c.rooms)
                .Where(c => c.students != null && c.rooms != null)
                .ToList();
            return View(contracts.ToList());
        }

        // GET: contracts/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            contracts contracts = db.contracts.Find(id);
            if (contracts == null)
            {
                return HttpNotFound();
            }
            return View(contracts);
        }

        // GET: contracts/Create
        public ActionResult Create()
        {
            if (!(IsAdmin() || IsStaff()))
                return RedirectToAction("Index");

            ViewBag.student_id = new SelectList(db.students, "id", "full_name");

            // Lấy phòng còn chỗ
            var rooms = db.rooms
                .ToList()
                .Where(r =>
                    db.contracts.Count(c => c.room_id == r.id) < r.room_types.max_capacity
                )
                .ToList();

            ViewBag.room_id = new SelectList(rooms, "id", "room_number");

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "id,student_id,room_id,start_date,end_date,status")] contracts contracts)
        {
            if (ModelState.IsValid)
            {
                var room = db.rooms
                    .Include(r => r.room_types)
                    .FirstOrDefault(r => r.id == contracts.room_id);

                if (room == null)
                {
                    ModelState.AddModelError("", "Phòng không tồn tại!");
                }
                else
                {
                    var current = db.contracts.Count(c => c.room_id == contracts.room_id);

                    if (current >= room.room_types.max_capacity)
                    {
                        ModelState.AddModelError("", "Phòng đã đầy!");
                    }
                    else
                    {
                        db.contracts.Add(contracts);
                        db.SaveChanges();
                        return RedirectToAction("Index");
                    }
                }
            }

            // load lại dropdown
            ViewBag.student_id = new SelectList(db.students, "id", "full_name", contracts.student_id);

            var rooms = db.rooms
                .Include(r => r.room_types)
                .ToList()
                .Where(r =>
                    db.contracts.Count(c => c.room_id == r.id) < r.room_types.max_capacity
                )
                .ToList();

            ViewBag.room_id = new SelectList(rooms, "id", "room_number", contracts.room_id);

            return View(contracts);
        }

        // GET: contracts/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            contracts contracts = db.contracts.Find(id);
            if (contracts == null)
            {
                return HttpNotFound();
            }
            ViewBag.room_id = new SelectList(db.rooms, "id", "room_number", contracts.room_id);
            ViewBag.student_id = new SelectList(db.students, "id", "student_code", contracts.student_id);
            return View(contracts);
        }

        // POST: contracts/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "id,student_id,room_id,start_date,end_date,status")] contracts contracts)
        {
            if (ModelState.IsValid)
            {
                db.Entry(contracts).State = System.Data.Entity.EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.room_id = new SelectList(db.rooms, "id", "room_number", contracts.room_id);
            ViewBag.student_id = new SelectList(db.students, "id", "student_code", contracts.student_id);
            return View(contracts);
        }

        // GET: contracts/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            contracts contracts = db.contracts.Find(id);
            if (contracts == null)
            {
                return HttpNotFound();
            }
            return View(contracts);
        }

        // POST: contracts/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            contracts contracts = db.contracts.Find(id);
            db.contracts.Remove(contracts);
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
