using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using FrozenInventorySystem.Filters;

namespace FrozenInventorySystem.Controllers
{
    [AuthenticationFilter]
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            ViewBag.NomUtilisateur = Session["NomUtilisateur"];
            ViewBag.TypeCompte = Session["TypeCompte"];
            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "À propos du système ColdStock Pro";
            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Page de contact";
            return View();
        }
    }
}