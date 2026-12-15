using System;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using QLKTX.Models;

namespace QLKTX.Controllers
{
    public class invoicesController : BaseController
    {
        QLKTXEntities db = new QLKTXEntities();

        // ===== DANH SÁCH =====
        public ActionResult Index()
        {
            var invoices = db.invoices
                .Include(i => i.rooms)
                .Include(i => i.usage_readings)
                .ToList();

            return View(invoices);
        }
        // ===== LẤY GIÁ PHÒNG THEO ROOM =====
        public JsonResult GetRoomPrice(int roomId)
        {
            var price = db.rooms
                .Where(r => r.id == roomId)
                .Select(r => r.room_types.price)
                .FirstOrDefault();

            return Json(price, JsonRequestBehavior.AllowGet);
        }
        // ===== TẠO =====
        public ActionResult Create()
        {
            if (!(IsAdmin() || IsStaff()))
                return RedirectToAction("Index");

            ViewBag.room_id =
                new SelectList(db.rooms, "id", "room_number");

            return View();
        }

        // ===== POST CREATE =====
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(
            invoices model,
            int electric_old,
            int electric_new,
            int water_old,
            int water_new)
        {
            if (ModelState.IsValid)
            {
                // tạo bản ghi điện nước
                usage_readings usage = new usage_readings();
                usage.room_id = model.room_id;
                usage.month = DateTime.Now.Month;
                usage.year = DateTime.Now.Year;
                usage.electric_old = electric_old;
                usage.electric_new = electric_new;
                usage.water_old = water_old;
                usage.water_new = water_new;

                db.usage_readings.Add(usage);
                db.SaveChanges();

                // gán usage vào hóa đơn
                model.usage_id = usage.id;

                // giá điện nước (có thể đổi sau)
                decimal electricPrice = 3500;
                decimal waterPrice = 15000;

                // tính tiền điện nước
                model.electric_cost =
                    (electric_new - electric_old) * electricPrice;

                model.water_cost =
                    (water_new - water_old) * waterPrice;

                // tổng tiền dịch vụ
                model.amount_service =
                    (model.electric_cost ?? 0)
                    + (model.water_cost ?? 0);

                // tiêu đề hóa đơn
                model.title =
                    "Hóa đơn tháng "
                    + usage.month + "/"
                    + usage.year;

                model.created_at = DateTime.Now;
                model.status = "Unpaid";

                db.invoices.Add(model);
                db.SaveChanges();

                return RedirectToAction("Index");
            }

            ViewBag.room_id =
                new SelectList(
                    db.rooms,
                    "id",
                    "room_number",
                    model.room_id
                );

            return View(model);
        }

        // ===== CHI TIẾT =====
        public ActionResult Details(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var invoice = db.invoices
                .Include(i => i.rooms)
                .Include(i => i.usage_readings)
                .FirstOrDefault(i => i.id == id);

            if (invoice == null)
                return HttpNotFound();

            return View(invoice);
        }

        // ===== EDIT =====
        public ActionResult Edit(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var invoice = db.invoices.Find(id);

            if (invoice == null)
                return HttpNotFound();

            ViewBag.room_id =
                new SelectList(
                    db.rooms,
                    "id",
                    "room_number",
                    invoice.room_id
                );

            return View(invoice);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(invoices model)
        {
            if (ModelState.IsValid)
            {
                var usage =
                    db.usage_readings.Find(model.usage_id);

                if (usage != null)
                {
                    decimal electricPrice = 3500;
                    decimal waterPrice = 15000;

                    model.electric_cost =
                        (usage.electric_new - usage.electric_old)
                        * electricPrice;

                    model.water_cost =
                        (usage.water_new - usage.water_old)
                        * waterPrice;
                }
                model.amount_service = 30000;
           
                db.Entry(model).State =
                    EntityState.Modified;

                db.SaveChanges();

                return RedirectToAction("Index");
            }

            ViewBag.room_id =
                new SelectList(
                    db.rooms,
                    "id",
                    "room_number",
                    model.room_id
                );

            return View(model);
        }

        // ===== XÓA =====
        public ActionResult Delete(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var invoice =
                db.invoices.Find(id);

            if (invoice == null)
                return HttpNotFound();

            return View(invoice);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var invoice =
                db.invoices.Find(id);

            if (invoice != null)
            {
                db.invoices.Remove(invoice);

                db.SaveChanges();
            }

            return RedirectToAction("Index");
        }

    }
}