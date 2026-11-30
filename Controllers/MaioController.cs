using Microsoft.AspNetCore.Mvc;
using fendadobiquini.Models;

namespace fendadobiquini.Controllers
{
    public class MaioController : Controller
    {
        public IActionResult Index()
        {
            var maios = CatalogoService.ObterTodos().OfType<Maio>().ToList();
            return View(maios);
        }
    }
}
