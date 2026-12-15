using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using QLKTX.Models;
using EntityState = System.Data.Entity.EntityState;

namespace QLKTX.Controllers
{
    public class roomsController : BaseController
    {
        QLKTXEntities db = new QLKTXEntities();

        // GET: rooms
        public ActionResult Index()
        {
            var rooms = db.rooms
                .Include(r => r.room_types)
                .ToList();

            // BẮT BUỘC phải có dòng này
            ViewBag.roomCounts = db.rooms.ToDictionary(
                r => r.id,
                r => db.contracts.Count(c => c.room_id == r.id)
            );

            return View(rooms);
        }

        // GET: rooms/Details/5
        public ActionResult Details(int id)
        {
            // 1. Lấy phòng
            var room = db.rooms.FirstOrDefault(r => r.id == id);

            if (room == null)
            {
                return HttpNotFound();
            }

           
            // 2. Đếm số sinh viên trong phòng (QUAN TRỌNG)
            var currentOccupancy = db.contracts
                                     .Count(c => c.room_id == id);

            // 3. Lấy sinh viên thông qua contracts
            var students = (from c in db.contracts
                            join s in db.students on c.student_id equals s.id
                            where c.room_id == id
                            select s).ToList();

            // Lấy sức chứa tối đa của phòng
            var capacity = db.room_types
                             .Where(rt => rt.id == room.room_type_id)
                             .Select(rt => rt.max_capacity)
                             .FirstOrDefault();

            // 4. Truyền sang View
            ViewBag.currentOccupancy = currentOccupancy;
            ViewBag.students = students;
            ViewBag.capacity = capacity;

            return View(room);
        }

        // GET: rooms/Create
        public ActionResult Create()
        {
            // chỉ Admin được tạo
            if (!IsAdmin())
                return RedirectToAction("Index");

            ViewBag.building_id = new SelectList(db.buildings, "id", "name");
            ViewBag.room_type_id = new SelectList(db.room_types, "id", "type_name");
            return View();
        }

        // POST: rooms/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "id,building_id,room_type_id,room_number,current_occupancy,status")] rooms rooms)
        {
            if (!IsAdmin())
                return RedirectToAction("Index");

            if (ModelState.IsValid)
            {
                db.rooms.Add(rooms);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.building_id = new SelectList(db.buildings, "id", "name", rooms.building_id);
            ViewBag.room_type_id = new SelectList(db.room_types, "id", "type_name", rooms.room_type_id);
            return View(rooms);
        }

        // GET: rooms/Edit/5
        public ActionResult Edit(int? id)
        {
            // Student không được sửa
            if (IsStudent())
                return RedirectToAction("Index");

            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            rooms rooms = db.rooms.Find(id);
            if (rooms == null)
                return HttpNotFound();

            ViewBag.building_id = new SelectList(db.buildings, "id", "name", rooms.building_id);
            ViewBag.room_type_id = new SelectList(db.room_types, "id", "type_name", rooms.room_type_id);
            return View(rooms);
        }

        // POST: rooms/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "id,building_id,room_type_id,room_number,current_occupancy,status")] rooms rooms)
        {
            if (IsStudent())
                return RedirectToAction("Index");

            if (ModelState.IsValid)
            {
                db.Entry(rooms).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.building_id = new SelectList(db.buildings, "id", "name", rooms.building_id);
            ViewBag.room_type_id = new SelectList(db.room_types, "id", "type_name", rooms.room_type_id);
            return View(rooms);
        }

        // GET: rooms/Delete/5
        public ActionResult Delete(int? id)
        {
            // chỉ Admin được xóa
            if (!IsAdmin())
                return RedirectToAction("Index");

            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            rooms rooms = db.rooms.Find(id);
            if (rooms == null)
                return HttpNotFound();

            return View(rooms);
        }

        // POST: rooms/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            if (!IsAdmin())
                return RedirectToAction("Index");

            rooms rooms = db.rooms.Find(id);
            db.rooms.Remove(rooms);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                db.Dispose();

            base.Dispose(disposing);
        }
    }
}