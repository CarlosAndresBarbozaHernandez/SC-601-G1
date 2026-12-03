using ProductDB.Business;
using System.Web.Mvc;

namespace ProductDB.Mvc.Controllers
{
    /// <summary>Acciones de usuario: la tabla no tiene llave primaria en ProductDB, por eso solo se consulta.</summary>
    [Authorize]
    public class UserActionsController : Controller
    {
        private readonly UserActionManager _manager;

        public UserActionsController()
        {
            _manager = new UserActionManager();
        }

        public ActionResult Index()
        {
            return View(_manager.GetAll());
        }
    }
}
