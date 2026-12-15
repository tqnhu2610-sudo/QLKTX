using QLKTX.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace QLKTX.Controllers
{
    public class DashboardController : BaseController
    {
        QLKTXEntities db = new QLKTXEntities();

        public ActionResult Index()
        {
            if (Session["username"] == null)
                return RedirectToAction("Index", "Login");

            // 🔐 Nếu là Student → chuyển sang trang riêng
            if (IsStudent())
                return RedirectToAction("MyDashboard");

            // 👥 Sinh viên
            ViewBag.TotalStudents = db.students.Count();

            // 🏠 Phòng
            ViewBag.TotalRooms = db.rooms.Count();
            ViewBag.AvailableRooms = db.rooms.Count(r => r.status == "Available");
            ViewBag.FullRooms = db.rooms.Count(r => r.status == "Full");

            // 💰 Doanh thu
            ViewBag.TotalRevenue = db.invoices.Any()
                ? db.invoices.Sum(i => (decimal?)i.total_amount) ?? 0
                : 0;

            // ⚠️ Hóa đơn chưa thanh toán
            ViewBag.UnpaidInvoices = db.invoices.Count(i => i.status == "Unpaid");

            // 📊 Sinh viên đang ở (có hợp đồng Active)
            ViewBag.ActiveStudents = db.contracts.Count(c => c.status == "Active");

            // 📢 Thông báo mới nhất
            ViewBag.Notifications = db.notifications
                .OrderByDescending(n => n.created_at)
                .Take(5)
                .ToList();
            return View();
        }

        // 🎓 Dashboard riêng cho Student
        public ActionResult MyDashboard()
        {
            int userId = (int)Session["user_id"];

            var student = db.students.FirstOrDefault(s => s.user_id == userId);

            if (student == null)
            {
                return Content("Không tìm thấy sinh viên"); // test nhanh
            }

            var contract = db.contracts
                .Include("rooms")
                .FirstOrDefault(c => c.student_id == student.id && c.status == "Active");

            var invoices = db.invoices
                .Where(i => db.contracts.Any(c => c.room_id == i.room_id && c.student_id == student.id))
                .ToList();

            ViewBag.Student = student;
            ViewBag.Contract = contract;
            ViewBag.Invoices = invoices;

            ViewBag.Notifications = db.notifications
                .OrderByDescending(n => n.created_at)
                .Take(3)
                .ToList();

            return View();
        }
    }
}