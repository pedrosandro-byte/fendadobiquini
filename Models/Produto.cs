namespace fendadobiquini.Models
{
    public class Produto
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public decimal Preco { get; set; }
        public string Categoria { get; set; } = string.Empty;

        public List<string> Imagens { get; set; } = new();
        public List<string> Tamanhos { get; set; } = new(); 
        public List<string> Cores { get; set; } = new();    
    }
}
