using Microsoft.AspNetCore.Mvc;
using fendadobiquini.Models;

namespace fendadobiquini.Controllers
{
    public class SaidaDePraiaController : Controller
    {
        public IActionResult Index()
        {
            var saidas = CatalogoService.ObterTodos().OfType<SaidaDePraia>().ToList();
            return View(saidas);
        }
    }
}
