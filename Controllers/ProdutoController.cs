using Microsoft.AspNetCore.Mvc;
using fendadobiquini.Models;

namespace fendadobiquini.Controllers
{
    public class ProdutoController : Controller
    {
        public IActionResult Index(string? categoria, string? busca)
        {
            var produtos = CatalogoService.ObterTodos().AsEnumerable();

            if (!string.IsNullOrWhiteSpace(categoria))
            {
                produtos = produtos.Where(p => p.Categoria.Equals(categoria, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrWhiteSpace(busca))
            {
                produtos = produtos.Where(p => p.Nome.Contains(busca, StringComparison.OrdinalIgnoreCase));
            }

            ViewData["CategoriaAtual"] = categoria;
            ViewData["BuscaAtual"] = busca;

            return View(produtos.ToList());
        }

        public IActionResult Detalhes(int id)
        {
            var produto = CatalogoService.BuscarPorId(id);

            if (produto == null)
            {
                return NotFound();
            }

            return View(produto);
        }
    }
}
