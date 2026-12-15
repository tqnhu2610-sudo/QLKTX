using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using QLKTX.Models;

namespace QLKTX.Controllers
{
    public class requestsController : BaseController
    {
        QLKTXEntities db = new QLKTXEntities();

        // =========================
        // 1. DANH SÁCH REQUEST
        // =========================
        public ActionResult Index()
        {
            var role = Session["role"]?.ToString();

            if (role == "Student")
            {
                int userId = (int)Session["user_id"];
                var student = db.students.FirstOrDefault(s => s.user_id == userId);

                var myRequests = db.requests
                    .Where(r => r.student_id == student.id)
                    .Include(r => r.students)
                    .ToList();

                return View(myRequests);
            }

            var requests = db.requests.Include(r => r.students).ToList();
            return View(requests);
        }

        // =========================
        // 2. CHI TIẾT
        // =========================
        public ActionResult Details(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var request = db.requests
                .Include(r => r.students)
                .Include(r => r.students.contracts.Select(c => c.rooms))
                .FirstOrDefault(r => r.id == id);

            if (request == null)
                return HttpNotFound();

            return View(request);
        }

        // =========================
        // 3. CREATE (STUDENT)
        // =========================
        public ActionResult Create()
        {
            if (!IsStudent())
                return RedirectToAction("Index");

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(requests req)
        {
            if (!IsStudent())
                return RedirectToAction("Index");

            int userId = (int)Session["user_id"];
            var student = db.students.FirstOrDefault(s => s.user_id == userId);

            req.student_id = student.id;
            req.status = "Pending";
            req.created_at = DateTime.Now;

            if (ModelState.IsValid)
            {
                db.requests.Add(req);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(req);
        }

        // =========================
        // 4. EDIT (STUDENT + ADMIN/STAFF)
        // =========================
        public ActionResult Edit(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var request = db.requests.Find(id);
            if (request == null)
                return HttpNotFound();

            var role = Session["role"]?.ToString();
            int userId = (int)Session["user_id"];
            var student = db.students.FirstOrDefault(s => s.user_id == userId);

            // ❌ Student không phải chủ
            if (role == "Student" && request.student_id != student.id)
            {
                return RedirectToAction("Index");
            }

            return View(request);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(requests req)
        {
            var request = db.requests.Find(req.id);
            if (request == null)
                return HttpNotFound();

            var role = Session["role"]?.ToString();
            int userId = (int)Session["user_id"];
            var student = db.students.FirstOrDefault(s => s.user_id == userId);

            // ❌ Student sửa request của người khác → chặn
            if (role == "Student" && request.student_id != student.id)
                return RedirectToAction("Index");

            // =========================
            // ✅ STUDENT
            // =========================
            if (role == "Student")
            {
                request.title = req.title;
                request.description = req.description;              
            }
            else
            {
                request.title = req.title;
                request.description = req.description;

                // ✔ Cho phép đổi trạng thái
                if (req.status == "Pending" || req.status == "Processing" || req.status == "Resolved")
                {
                    request.status = req.status;
                }
            }

            db.SaveChanges();
            return RedirectToAction("Index");
        }
        // =========================
        // 5. DELETE (STUDENT + ADMIN)
        // =========================
        public ActionResult Delete(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var request = db.requests.Find(id);
            if (request == null)
                return HttpNotFound();

            var role = Session["role"]?.ToString();
            int userId = (int)Session["user_id"];
            var student = db.students.FirstOrDefault(s => s.user_id == userId);

            if (role == "Student" && request.student_id != student.id)
            {
                return RedirectToAction("Index");
            }

            return View(request);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var request = db.requests.Find(id);
            if (request == null)
                return HttpNotFound();

            var role = Session["role"]?.ToString();
            int userId = (int)Session["user_id"];
            var student = db.students.FirstOrDefault(s => s.user_id == userId);

            if (role == "Student" && request.student_id != student.id)
            {
                return RedirectToAction("Index");
            }

            db.requests.Remove(request);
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