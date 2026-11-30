using Microsoft.AspNetCore.Mvc;
using fendadobiquini.Models;

namespace fendadobiquini.Controllers
{
    public class CarrinhoController : Controller
    {
        private static readonly List<ItemCarrinho> _itens = new();

        public IActionResult Index()
        {
            ViewData["QtdCarrinho"] = _itens.Sum(i => i.Quantidade);
            return View(_itens);
        }

        [HttpPost]
        public IActionResult Adicionar(int produtoId, string cor, string tamanho)
        {
            var produto = CatalogoService.BuscarPorId(produtoId);
            if (produto == null)
            {
                return NotFound();
            }

            var itemExistente = _itens.FirstOrDefault(i =>
                i.Produto.Id == produtoId &&
                i.Cor == cor &&
                i.Tamanho == tamanho);

            if (itemExistente != null)
            {
                itemExistente.Quantidade++;
            }
            else
            {
                _itens.Add(new ItemCarrinho
                {
                    Produto = produto,
                    Cor = cor,
                    Tamanho = tamanho,
                    Quantidade = 1
                });
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Remover(int produtoId, string cor, string tamanho)
        {
            var item = _itens.FirstOrDefault(i =>
                i.Produto.Id == produtoId &&
                i.Cor == cor &&
                i.Tamanho == tamanho);

            if (item != null)
            {
                _itens.Remove(item);
            }

            return RedirectToAction("Index");
        }

        private Produto? BuscarProdutoPorId(int id)
        {
            var todosProdutos = new List<Produto>
            {
                new Biquini { Id = 1, Nome = "Biquíni Cortininha Tropical", Preco = 129.90m, Categoria = "Biquini", Imagens = new List<string> { "/images/biquinis/biquini-tropical-1.jpg" } },
                new Biquini { Id = 2, Nome = "Biquíni Meia-Taça Sol", Preco = 149.90m, Categoria = "Biquini", Imagens = new List<string> { "/images/biquinis/biquini-sol-1.jpg" } },
                new Acessorio { Id = 10, Nome = "Chapéu de Praia Aba Larga", Preco = 89.90m, Categoria = "Acessorio", Imagens = new List<string> { "/images/acessorios/chapeu-palha.jpg" } },
                new Maio { Id = 20, Nome = "Maiô Engana Mamãe Recortes", Preco = 169.90m, Categoria = "Maio", Imagens = new List<string> { "/images/maios/maio-1.jpg" } },
                new Maio { Id = 21, Nome = "Maiô Clássico Um Ombro Só", Preco = 159.90m, Categoria = "Maio", Imagens = new List<string> { "/images/maios/maio-2.jpg" } },
                new SaidaDePraia { Id = 30, Nome = "Kimono Longo Fluido", Preco = 139.90m, Categoria = "SaidaDePraia", Imagens = new List<string> { "/images/saidas-de-praia/saida-1.jpg" } },
                new SaidaDePraia { Id = 31, Nome = "Saia Pareô Amarração", Preco = 99.90m, Categoria = "SaidaDePraia", Imagens = new List<string> { "/images/saidas-de-praia/saida-2.jpg" } },
                new Vestido { Id = 40, Nome = "Vestido Midi Fenda Lateral", Preco = 189.90m, Categoria = "Vestido", Imagens = new List<string> { "/images/vestidos/vestido-1.jpg" } },
                new Vestido { Id = 41, Nome = "Vestido Curto Alcinha Verão", Preco = 149.90m, Categoria = "Vestido", Imagens = new List<string> { "/images/vestidos/vestido-2.jpg" } },
                new Promocao { Id = 50, Nome = "Conjunto Biquíni Lacinho Verão", Preco = 139.90m, PrecoPromocional = 89.90m, Categoria = "Promocao", Imagens = new List<string> { "/images/promocoes/promo-1.jpg" } },
                new Promocao { Id = 51, Nome = "Canga Toalha Estampada", Preco = 99.90m, PrecoPromocional = 59.90m, Categoria = "Promocao", Imagens = new List<string> { "/images/promocoes/promo-2.jpg" } }
            };

            return todosProdutos.FirstOrDefault(p => p.Id == id);
        }
    }
}
