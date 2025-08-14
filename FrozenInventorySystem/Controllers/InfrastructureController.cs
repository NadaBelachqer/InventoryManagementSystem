using System.Web.Mvc;
using FrozenInventorySystem.Filters;

namespace FrozenInventorySystem.Controllers
{
    [AuthenticationFilter]
    public class InfrastructureController : Controller
    {
        public ActionResult Index()
        {
            ViewBag.Message = "Gestion de l'Infrastructure - Chambres Froides";
            return View();
        }

        public ActionResult Fregons()
        {
            ViewBag.Message = "Gestion des Frégons";
            return View();
        }

        public ActionResult Zones()
        {
            ViewBag.Message = "Gestion des Zones";
            return View();
        }
    }
}
