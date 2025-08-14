using System.Web.Mvc;
using FrozenInventorySystem.Filters;

namespace FrozenInventorySystem.Controllers
{
    [AuthenticationFilter]
    public class ProduitsController : Controller
    {
        public ActionResult Index()
        {
            ViewBag.Message = "Gestion des Produits";
            return View();
        }
    }
}
