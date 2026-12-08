using ProductDB.Business;
using ProductDB.Models;
using System;
using System.Web.Mvc;

namespace ProductDB.Mvc.Controllers
{
    [Authorize]
    public class NotificationsController : Controller
    {
        private readonly NotificationManager _manager;

        public NotificationsController()
        {
            _manager = new NotificationManager();
        }

        private const int PageSize = 20;

        // filtro: "errores" (por defecto, solo errores de Background Tasks) o "todas"
        public ActionResult Index(
            string filtro = "errores",
            int page = 1,
            bool create = false,
            int? detailsId = null,
            int? editId = null,
            int? deleteId = null)
        {
            var result = _manager.GetPage(filtro != "todas", page, PageSize);
            var items = result.Items;
            ViewBag.Paging = result;

            ViewBag.ShowCreate = create;

            if (detailsId.HasValue)
                ViewBag.Detail = _manager.GetById(detailsId.Value);

            if (editId.HasValue)
                ViewBag.Edit = _manager.GetById(editId.Value);

            if (deleteId.HasValue)
                ViewBag.Delete = _manager.GetById(deleteId.Value);

            return View(items);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(NotificationDto dto)
        {
            if (ModelState.IsValid)
            {
                _manager.Add(dto);
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(NotificationDto dto)
        {
            if (ModelState.IsValid)
            {
                _manager.Update(dto);
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
        {
            try
            {
                _manager.Delete(id);
            }
            catch (Exception)
            {
                TempData["Error"] = "No se puede eliminar: el registro está relacionado con otros datos.";
            }

            return RedirectToAction("Index");
        }
    }
}
