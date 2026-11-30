namespace fendadobiquini.Models
{
    public class ItemCarrinho
    {
        public Produto Produto { get; set; } = new();
        public string Cor { get; set; } = string.Empty;
        public string Tamanho { get; set; } = string.Empty;
        public int Quantidade { get; set; } = 1;

        public decimal PrecoUnitario => Produto is Promocao promo ? promo.PrecoPromocional : Produto.Preco;
        public decimal Subtotal => PrecoUnitario * Quantidade;
    }
}
