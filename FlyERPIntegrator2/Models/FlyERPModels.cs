namespace FlyERPIntegrador.Models
{
    public class SendResult
    {
        public int Linha { get; set; }
        public bool Sucesso { get; set; }
        public string Identificador { get; set; } = "";
        public string Mensagem { get; set; } = "";
        public Dictionary<string, string>? DadosOriginais { get; set; }
    }
}
