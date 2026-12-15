using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using QLKTX.Models;
using EntityState = System.Data.Entity.EntityState;

namespace QLKTX.Controllers
{
    public class studentsController : BaseController
    {
        QLKTXEntities db = new QLKTXEntities();

        // ================= INDEX =================
        public ActionResult Index(string search)
        {
            var data = db.students.AsQueryable();

            if (IsStudent())
            {
                int userId = (int)Session["user_id"];
                data = data.Where(s => s.user_id == userId);
            }

            if (!string.IsNullOrEmpty(search))
            {
                data = data.Where(s =>
                    s.full_name.Contains(search) ||
                    s.student_code.Contains(search));
            }

            return View(data.ToList());
        }

        // ================= DETAILS =================
        public ActionResult Details(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var student = db.students.Find(id);
            if (student == null)
                return HttpNotFound();

            if (IsStudent())
            {
                int userId = (int)Session["user_id"];
                if (student.user_id != userId)
                    return RedirectToAction("Index");
            }

            return View(student);
        }

        // ================= CREATE =================
        public ActionResult Create()
        {
            if (!(IsAdmin() || IsStaff()))
                return RedirectToAction("Index");

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(students student)
        {
            if (!(IsAdmin() || IsStaff()))
                return RedirectToAction("Index");

            if (ModelState.IsValid)
            {
                // 1. Tạo user trước
                var user = new users
                {
                    username = student.student_code, // dùng mã SV làm username
                    password = "123456", // mật khẩu mặc định
                    role = "Student",
                    is_active = true
                };

                db.users.Add(user);
                db.SaveChanges();

                // 2. Gán user_id cho student
                student.user_id = user.id;

                // 3. Thêm student
                db.students.Add(student);
                db.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(student);
        }

        // ================= EDIT =================
        public ActionResult Edit(int? id)
        {
            if (!(IsAdmin() || IsStaff()))
                return RedirectToAction("Index");

            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var student = db.students.Find(id);
            if (student == null)
                return HttpNotFound();

            return View(student);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(students student)
        {
            if (!(IsAdmin() || IsStaff()))
                return RedirectToAction("Index");

            if (ModelState.IsValid)
            {
                db.Entry(student).State = EntityState.Modified;
                db.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(student);
        }

        // ================= DELETE =================
        public ActionResult Delete(int? id)
        {
            if (!IsAdmin())
                return RedirectToAction("Index");

            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var student = db.students.Find(id);
            if (student == null)
                return HttpNotFound();

            return View(student);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            if (!IsAdmin())
                return RedirectToAction("Index");

            var student = db.students.Find(id);

            // Không cho xóa nếu có dữ liệu liên quan
            if (student.contracts.Any() || student.requests.Any())
            {
                TempData["Error"] = "Không thể xóa sinh viên này!";
                return RedirectToAction("Index");
            }

            // Xóa user trước
            var user = db.users.Find(student.user_id);
            if (user != null)
            {
                db.users.Remove(user);
            }

            // Xóa student
            db.students.Remove(student);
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