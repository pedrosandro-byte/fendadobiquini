namespace fendadobiquini.Models
{
    public class Acessorio : Produto
    {        public string TipoAcessorio { get; set; } = string.Empty; 
        public string Material { get; set; } = string.Empty;      
        public bool ProtecaoUV { get; set; }                      
        public bool TamanhoUnico { get; set; } = true;                  

        public void ConfigurarTamanhoPadrao()
        {
            if (TamanhoUnico && Tamanhos.Count == 0)
            {
                Tamanhos.Add("Único");
            }
        }

        public string ObterSeloDestaque()
        {
            if (ProtecaoUV)
            {
                return $"Proteção UV • {Material}";
            }

            return !string.IsNullOrWhiteSpace(Material)
                ? $"Feito em {Material}"
                : TipoAcessorio;
        }
    }
}
