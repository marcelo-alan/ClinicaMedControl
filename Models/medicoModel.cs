using System.ComponentModel.DataAnnotations;

namespace clinicaMedControl.Models
{
    public class medicoModel
    {   
        public string? Nome { get; set; }
        [Key] public string? Crm { get; set; }
        public DateOnly DataNascimento { get; set; }
        public string? Genero { get; set; }
        public string? Telefone { get; set; }
        public string? Email { get; set; }
        public DateTime DataCadastro { get; set; } = DateTime.Now;
        public medicoModel(string? nome, string? Crm, DateOnly DataNascimento, string? genero,string? Email)
        {
            this.Nome = nome;
            this.Crm = Crm;
            this.DataNascimento = DataNascimento;
            this.Genero = genero;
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
 