namespace AtendimentoAPI.Models
{
    public class Atendimento
    {
        public int ID { get; set; }
        public int NumeroSequencial { get; set; }
        public int PacienteID { get; set; }
        public DateTime DataHoraChegada { get; set; }
        public string Status { get; set; } // Ex: Em Atendimento, Finalizado

        public Paciente Paciente { get; set; }
        public Triagem Triagem { get; set; }

    }
}
