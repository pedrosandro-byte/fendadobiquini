namespace fendadobiquini.Models
{
    public class Maio : Produto
    {
        public string TipoDecote { get; set; } = string.Empty; 
        public bool PossuiBojo { get; set; }
        public bool UsoComoBody { get; set; }                

        public string ObterEtiquetaVersatilidade()
        {
            return UsoComoBody ? "2 em 1: Maiô & Body" : "Moda Praia";
        }
    }
}
