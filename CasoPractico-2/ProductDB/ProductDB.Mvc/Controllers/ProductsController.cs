using ProductDB.Business;
using ProductDB.Models;
using System;
using System.Web.Mvc;

namespace ProductDB.Mvc.Controllers
{
    [Authorize]
    public class ProductsController : Controller
    {
        private readonly ProductManager _manager;

        public ProductsController()
        {
            _manager = new ProductManager();
        }

        public ActionResult Index(
            bool create = false,
            int? detailsId = null,
            int? editId = null,
            int? deleteId = null)
        {
            var items = _manager.GetAll();

            ViewBag.ShowCreate = create;

            if (detailsId.HasValue)
                ViewBag.Detail = _manager.GetById(detailsId.Value);

            if (editId.HasValue)
                ViewBag.Edit = _manager.GetById(editId.Value);

            if (deleteId.HasValue)
                ViewBag.Delete = _manager.GetById(deleteId.Value);

            ViewBag.CategoryItems = new CategoryManager().GetItems();
            ViewBag.SupplierItems = new SupplierManager().GetItems();
            ViewBag.InventoryItems = new InventoryManager().GetItems();

            return View(items);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(ProductDto dto)
        {
            if (ModelState.IsValid)
            {
                _manager.Add(dto);
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(ProductDto dto)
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
