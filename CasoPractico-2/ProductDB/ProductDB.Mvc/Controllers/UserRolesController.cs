using ProductDB.Business;
using System.Web.Mvc;

namespace ProductDB.Mvc.Controllers
{
    /// <summary>Usuarios por rol: la tabla no tiene llave primaria en ProductDB, por eso solo se consulta.</summary>
    [Authorize]
    public class UserRolesController : Controller
    {
        private readonly UserRoleManager _manager;

        public UserRolesController()
        {
            _manager = new UserRoleManager();
        }

        public ActionResult Index()
        {
            return View(_manager.GetAll());
        }
    }
}
