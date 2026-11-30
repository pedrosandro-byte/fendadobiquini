using Microsoft.AspNetCore.Mvc;
using fendadobiquini.Models;

namespace fendadobiquini.Controllers
{
    public class AcessorioController : Controller
    {
        public IActionResult Index()
        {
            var acessorios = CatalogoService.ObterTodos().OfType<Acessorio>().ToList();
            return View(acessorios);
        }
    }
}
