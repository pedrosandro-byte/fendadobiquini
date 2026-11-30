using Microsoft.AspNetCore.Mvc;
using fendadobiquini.Models;

namespace fendadobiquini.Controllers
{
    public class BiquiniController : Controller
    {
        public IActionResult Index()
        {
            var biquinis = CatalogoService.ObterTodos().OfType<Biquini>().ToList();
            return View(biquinis);
        }
    }
}
