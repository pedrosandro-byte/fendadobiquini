namespace fendadobiquini.Models
{
    public static class CatalogoService
    {
        public static List<Produto> ObterTodos()
        {
            return new List<Produto>
            {
        new Biquini { Id = 1, Nome = "Biquíni Cortininha Tropical", Preco = 129.90m, Categoria = "Biquini", ModeloTop = "Cortininha", ModeloCalcinha = "Asa delta", PossuiBojo = true, Imagens = new List<string> { "/images/Biquini/biquini-tropical-1.jpg" }, Tamanhos = new List<string> { "P", "M", "G" }, Cores = new List<string> { "Estampado" } },
        new Biquini { Id = 2, Nome = "Biquíni Meia-Taça Amarelo", Preco = 149.90m, Categoria = "Biquini", ModeloTop = "Meia-taça", ModeloCalcinha = "Hot pant", PossuiBojo = true, Imagens = new List<string> { "/images/Biquini/biquini-sol-1.jpg" }, Tamanhos = new List<string> { "38", "40", "42", "44" }, Cores = new List<string> { "Amarelo" } },

        new Acessorio { Id = 10, Nome = "Chapéu de Praia Aba Larga", Preco = 89.90m, Categoria = "Acessorio", TipoAcessorio = "Chapéu", Material = "Palha Natural", ProtecaoUV = true, Imagens = new List<string> { "/images/Acessorio/chapeu-palha.jpg" }, Tamanhos = new List<string> { "Único" }, Cores = new List<string> { "Bege", "Marrom" } },

        new Maio { Id = 20, Nome = "Maiô Engana Mamãe Recortes", Preco = 169.90m, Categoria = "Maio", TipoDecote = "Frente única", PossuiBojo = true, UsoComoBody = true, Imagens = new List<string> { "/images/Maio/maio-1.jpg" }, Tamanhos = new List<string> { "P", "M", "G", "GG" }, Cores = new List<string> { "Azul Marinho" } },
        new Maio { Id = 21, Nome = "Maiô Clássico Um Ombro Só", Preco = 159.90m, Categoria = "Maio", TipoDecote = "Um ombro só", PossuiBojo = false, UsoComoBody = true, Imagens = new List<string> { "/images/Maio/maio-2.jpg" }, Tamanhos = new List<string> { "38", "40", "42" }, Cores = new List<string> { "Preto" } },

        new SaidaDePraia { Id = 30, Nome = "Kimono Longo Fluido", Preco = 139.90m, Categoria = "SaidaDePraia", Estilo = "Kimono", Tecido = "Viscose leve", Transparente = true, Imagens = new List<string> { "/images/SaidaDePraia/saida-1.jpg" }, Tamanhos = new List<string> { "Único" }, Cores = new List<string> { "Estampado Floral" } },
        new SaidaDePraia { Id = 31, Nome = "Saia Pareô Amarração", Preco = 99.90m, Categoria = "SaidaDePraia", Estilo = "Pareô", Tecido = "Tule", Transparente = true, Imagens = new List<string> { "/images/SaidaDePraia/saida-2.jpg" }, Tamanhos = new List<string> { "P", "M", "G" }, Cores = new List<string> { "Preto" } },

        new Vestido { Id = 40, Nome = "Vestido Midi Fenda Lateral", Preco = 189.90m, Categoria = "Vestido", Comprimento = "Midi", Tecido = "Linho misto", PossuiForro = true, Imagens = new List<string> { "/images/Vestido/vestido-1.jpg" }, Tamanhos = new List<string> { "P", "M", "G" }, Cores = new List<string> { "Areia", "Off-White" } },
        new Vestido { Id = 41, Nome = "Vestido Curto Alcinha Verão", Preco = 149.90m, Categoria = "Vestido", Comprimento = "Curto", Tecido = "Algodão", PossuiForro = true, Imagens = new List<string> { "/images/Vestido/vestido-2.jpg" }, Tamanhos = new List<string> { "36", "38", "40", "42" }, Cores = new List<string> { "Amarelo", "Azul Claro" } },

        new Promocao { Id = 50, Nome = "Conjunto Biquíni Lacinho Verão", Preco = 139.90m, PrecoPromocional = 89.90m, Categoria = "Promocao", Imagens = new List<string> { "/images/Promocao/promo-1.jpg" }, Tamanhos = new List<string> { "P", "M" }, Cores = new List<string> { "Rosa Neon", "Turquesa" } },
        new Promocao { Id = 51, Nome = "Canga Toalha Estampada", Preco = 99.90m, PrecoPromocional = 59.90m, Categoria = "Promocao", Imagens = new List<string> { "/images/Promocao/promo-2.jpg" }, Tamanhos = new List<string> { "Único" }, Cores = new List<string> { "Estampado" } }
            };
        }

        public static Produto? BuscarPorId(int id) => ObterTodos().FirstOrDefault(p => p.Id == id);
    }
}

