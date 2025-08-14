using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web.Mvc;
using System.Web.Security;
using FrozenInventorySystem.Models;

namespace FrozenInventorySystem.Controllers
{
    public class AccountController : Controller
    {
        private FrozenInventoryContext db = new FrozenInventoryContext();

        // GET: Account/Login
        public ActionResult Login(string returnUrl = null)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        // POST: Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(LoginViewModel model, string returnUrl = null)
        {
            if (ModelState.IsValid)
            {
                string hashedPassword = HashPassword(model.Password);
                
                var utilisateur = db.Utilisateurs.FirstOrDefault(u => 
                    u.Login == model.Username && 
                    u.MotDePasseHash == hashedPassword && 
                    u.Actif);

                if (utilisateur != null)
                {
                    // Créer le ticket d'authentification
                    FormsAuthentication.SetAuthCookie(utilisateur.Login, model.RememberMe);
                    
                    // Stocker les informations utilisateur en session
                    Session["UtilisateurID"] = utilisateur.UtilisateurID;
                    Session["NomUtilisateur"] = utilisateur.Nom;
                    Session["TypeCompte"] = utilisateur.TypeCompte;

                    if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                    {
                        return Redirect(returnUrl);
                    }
                    else
                    {
                        return RedirectToAction("Index", "Home");
                    }
                }
                else
                {
                    ModelState.AddModelError("", "Nom d'utilisateur ou mot de passe incorrect.");
                }
            }

            return View(model);
        }

        // GET: Account/Logout
        public ActionResult Logout()
        {
            FormsAuthentication.SignOut();
            Session.Clear();
            return RedirectToAction("Login");
        }

        private string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(hashedBytes);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
