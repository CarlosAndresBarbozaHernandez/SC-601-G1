using ProductDB.Business;
using ProductDB.Models;
using System;
using System.Web.Mvc;

namespace ProductDB.Mvc.Controllers
{
    [Authorize]
    public class ComponentsController : Controller
    {
        private readonly ComponentManager _manager;

        public ComponentsController()
        {
            _manager = new ComponentManager();
        }

        public ActionResult Index(
            bool create = false,
            decimal? detailsId = null,
            decimal? editId = null,
            decimal? deleteId = null)
        {
            var items = _manager.GetAll();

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
        public ActionResult Create(ComponentDto dto)
        {
            if (ModelState.IsValid)
            {
                _manager.Add(dto);
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(ComponentDto dto)
        {
            if (ModelState.IsValid)
            {
                _manager.Update(dto);
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(decimal id)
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
