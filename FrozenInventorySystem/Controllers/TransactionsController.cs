using System.Web.Mvc;
using FrozenInventorySystem.Filters;

namespace FrozenInventorySystem.Controllers
{
    [AuthenticationFilter]
    public class TransactionsController : Controller
    {
        public ActionResult Index()
        {
            ViewBag.Message = "Gestion des Transactions";
            return View();
        }

        public ActionResult BonsEntree()
        {
            ViewBag.Message = "Bons d'Entrée";
            return View();
        }

        public ActionResult BonsSortie()
        {
            ViewBag.Message = "Bons de Sortie";
            return View();
        }
    }
}
