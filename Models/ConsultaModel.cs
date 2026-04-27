namespace clinicaMedControl.Models
{
    public class ConsultaModel
    {
        public int Id { get; set; }
        public string? CpfPaciente { get; set; }
        public string? CrmMedico { get; set; }
        public DateTime DataHora { get; set; }
    }
}
