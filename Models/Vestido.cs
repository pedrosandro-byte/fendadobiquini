namespace fendadobiquini.Models
{
    public class Vestido : Produto
    {
        public string Comprimento { get; set; } = string.Empty; 
        public string Tecido { get; set; } = string.Empty;     
        public bool PossuiForro { get; set; }
    }
}
