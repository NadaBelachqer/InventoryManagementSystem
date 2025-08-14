using System.Web.Mvc;
using FrozenInventorySystem.Filters;

namespace FrozenInventorySystem.Controllers
{
    [AuthenticationFilter]
    public class RapportsController : Controller
    {
        public ActionResult Index()
        {
            ViewBag.Message = "Rapports et Statistiques";
            return View();
        }
    }
}
