namespace fendadobiquini.Models
{
    public class Biquini : Produto
    {
        public string ModeloTop { get; set; } = string.Empty;    
        public string ModeloCalcinha { get; set; } = string.Empty; 
        public bool PossuiBojo { get; set; }
        public bool VendaSeparada { get; set; }                   

        public string ObterResumoModelo()
        {
            string bojo = PossuiBojo ? "Com bojo" : "Sem bojo";
            return $"{ModeloTop} • {ModeloCalcinha} ({bojo})";
        }
    }
}
