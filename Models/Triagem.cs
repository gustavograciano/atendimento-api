namespace AtendimentoAPI.Models
{
    public class Triagem
    {
        public int Id { get; set; }
        public int AtendimentoId { get; set; }
        public string Sintomas { get; set; }
        public string PressaoArterial { get; set; }
        public float Peso { get; set; }
        public float Altura { get; set; }
        public string Especialidade { get; set; }

    }
}
