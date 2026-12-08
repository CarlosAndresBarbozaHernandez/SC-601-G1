using ProductDB.Business;
using ProductDB.Business.Security;
using ProductDB.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace ProductDB.Mvc.Controllers
{
    /// <summary>
    /// Pantalla de Background Tasks.
    ///  - Cualquier usuario con sesión: ver las tareas y sus estados.
    ///  - Solo Administrator o Manager (según dbo.Users / dbo.Roles): crear tareas.
    /// </summary>
    [Authorize]
    public class TasksController : Controller
    {
        private readonly TaskManager _manager;
        private readonly TaskPermissionManager _permissions;

        public TasksController()
        {
            _manager = new TaskManager();
            _permissions = new TaskPermissionManager();
        }

        // GET: Tasks
        public ActionResult Index()
        {
            return IndexView(new ProductTaskParameters());
        }

        // GET: Tasks/Table  -> la pantalla lo pide cada 5 segundos para refrescar los estados
        [OutputCache(NoStore = true, Duration = 0)]
        public ActionResult Table()
        {
            try
            {
                return PartialView("_TasksTable", _manager.GetAll().ToList());
            }
            catch (Exception ex)
            {
                Response.StatusCode = 500;
                Response.TrySkipIisCustomErrors = true;
                return Content("No se pudieron cargar las tareas: " + ex.Message);
            }
        }

        // POST: Tasks/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(ProductTaskParameters parameters)
        {
            // Control de acceso en el BACKEND (aunque alguien envíe el formulario a mano)
            if (!CanCreate())
            {
                TempData["Error"] = "No tiene permiso para crear tareas. Solo los roles Administrator y Manager pueden hacerlo.";
                return RedirectToAction("Index");
            }

            if (!ModelState.IsValid)
                return IndexView(parameters);

            try
            {
                var id = _manager.CreateProductTask(parameters, User.Identity.Name);
                TempData["Success"] = "Tarea #" + id + " creada con estado 'new'. Se procesará en los próximos segundos.";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "No se pudo crear la tarea: " + ex.Message);
                return IndexView(parameters);
            }
        }

        // POST: Tasks/GenerateDemo  -> botón "Generar tareas" (40 productos del script, en orden)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GenerateDemo()
        {
            if (!CanCreate())
            {
                TempData["Error"] = "No tiene permiso para generar tareas. Solo los roles Administrator y Manager pueden hacerlo.";
                return RedirectToAction("Index");
            }

            try
            {
                var count = _manager.CreateDemoTasks(User.Identity.Name);
                TempData["Success"] = count + " tareas creadas con estado 'new'. Se procesarán una por una, en orden (FIFO).";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "No se pudieron generar las tareas: " + ex.Message;
            }
            return RedirectToAction("Index");
        }

        // POST: Tasks/ResetDemo  -> botón "Resetear" (deja la demo en cero)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ResetDemo()
        {
            if (!CanCreate())
            {
                TempData["Error"] = "No tiene permiso para resetear. Solo los roles Administrator y Manager pueden hacerlo.";
                return RedirectToAction("Index");
            }

            try
            {
                var r = _manager.ResetDemo();
                TempData["Success"] = string.Format(
                    "Demo reseteada: se borraron {0} producto(s), {1} inventario(s), {2} categoría(s) y {3} tarea(s).",
                    r.Products, r.Inventories, r.Categories, r.Tasks);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "No se pudo resetear: " + ex.Message;
            }
            return RedirectToAction("Index");
        }

        private bool CanCreate()
        {
            try
            {
                return _permissions.CanCreateTasks(User.Identity.Name);
            }
            catch (Exception)
            {
                return false;   // si no se puede verificar, por seguridad no se permite
            }
        }

        private ActionResult IndexView(ProductTaskParameters form)
        {
            // Control de acceso en el FRONTEND: solo se muestra el formulario a quien puede usarlo
            ViewBag.CanCreate = CanCreate();

            try
            {
                ViewBag.Tasks = _manager.GetAll().ToList();
            }
            catch (Exception ex)
            {
                ViewBag.Tasks = new List<TaskDto>();
                ViewBag.LoadError = "No se pudieron cargar las tareas: " + ex.Message;
            }

            return View("Index", form);
        }
    }
}
