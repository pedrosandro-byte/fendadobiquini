using Microsoft.AspNetCore.Mvc;
using fendadobiquini.Models;

namespace fendadobiquini.Controllers
{
    public class VestidoController : Controller
    {
        public IActionResult Index()
        {
            var vestidos = CatalogoService.ObterTodos().OfType<Vestido>().ToList();
            return View(vestidos);
        }
    }
}
