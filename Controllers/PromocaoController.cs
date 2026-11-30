using Microsoft.AspNetCore.Mvc;
using fendadobiquini.Models;

namespace fendadobiquini.Controllers
{
    public class PromocaoController : Controller
    {
        public IActionResult Index()
        {
            var promocoes = CatalogoService.ObterTodos().OfType<Promocao>().ToList();
            return View(promocoes);
        }
    }
}
