namespace clinicaMedControl.Models
{
    public class ProntuarioModel
    {
        public int Id { get; set; }
        public string? CpfPaciente { get; set; }
        public string? CrmMedico { get; set; }
        public string? Sintomas { get; set; }
        public string? Diagnostico { get; set; }
        public string? Medicamentos { get; set; }
        public string? AlergiasDetectadas { get; set; }
        public DateTime DataAtendimento { get; set; }
    }
}
