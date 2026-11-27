using Microsoft.AspNetCore.Mvc;

namespace MVC.PL.Controllers
{
    public class PatientsController : Controller
    {
        // GET: PatientsController
        public ActionResult Index()
        {
            return View();
        }

    }
}
