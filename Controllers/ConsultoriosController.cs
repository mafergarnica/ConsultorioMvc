using Microsoft.AspNetCore.Mvc;

namespace ConsultorioMvc.Controllers
{
    public class ConsultoriosController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
