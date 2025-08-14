using System.Web.Mvc;
using FrozenInventorySystem.Filters;

namespace FrozenInventorySystem.Controllers
{
    [AuthenticationFilter]
    public class ClientsController : Controller
    {
        public ActionResult Index()
        {
            ViewBag.Message = "Gestion des Clients";
            return View();
        }
    }
}
