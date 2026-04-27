using System.ComponentModel.DataAnnotations;

namespace clinicaMedControl.Models
{
    public class PacienteModel
    {
        public string? Nome { get; set; }
        [Key] public string? Cpf { get; set; } 
        public DateOnly DataNascimento { get; set; } 
        public string? Genero { get; set; }
        public string? Telefone { get; set; }
        public string? Prioridade { get; set; } 
        public string? Email { get; set; }
        public string Alergias { get; set; }
        public DateTime DataCadastro { get; set; } = DateTime.Now;
        public PacienteModel(string? nome, string? cpf, DateOnly DataNascimento, string? genero, string? prioridade, string? Email)
        {
            this.Nome = nome;
            this.Cpf = cpf;
            this.DataNascimento = DataNascimento;
            this.Genero = genero;
            this.Prioridade = prioridade;
            this.Email = Email;
        }
        public int? Idade
        {
            get
            {
                var hoje = DateOnly.FromDateTime(DateTime.Now);
                int idade = hoje.Year - DataNascimento.Year;
                if (DataNascimento > hoje.AddYears(-idade)) idade--;
                return idade;
            }
        }
    }
}