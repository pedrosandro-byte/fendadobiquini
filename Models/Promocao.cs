namespace fendadobiquini.Models
{
    public class Promocao : Produto
    {
        public decimal PrecoPromocional { get; set; }
        public DateTime DataFimPromocao { get; set; }

        public int CalcularPorcentagemDesconto()
        {
            if (Preco <= 0 || PrecoPromocional >= Preco)
                return 0;

            decimal desconto = ((Preco - PrecoPromocional) / Preco) * 100;
            return (int)Math.Round(desconto);
        }
    }
}
