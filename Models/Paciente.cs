namespace clinicaMedControl.Models
{
    public class Paciente
    {
        public int? Id { get; set; } 
        public string? Nome { get; set; }
        public string? Cpf { get; set; } 
        public DateOnly DataNascimento { get; set; } 
        public string? Genero { get; set; }
        public string? Telefone { get; set; }
        public string? Prioridade { get; set; } 
        public DateTime DataCadastro { get; set; } = DateTime.Now;
        public Paciente(string? nome, string? cpf, DateOnly DataNascimento, string? genero, string? prioridade)
        {
            this.Nome = nome;
            this.Cpf = cpf;
            this.DataNascimento = DataNascimento;
            this.Genero = genero;
            this.Prioridade = prioridade;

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