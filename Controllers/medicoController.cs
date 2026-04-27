using clinicaMedControl.Data; // Importante para o ClinicaContext
using clinicaMedControl.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore; // Necessário para consultas avançadas

namespace clinicaMedControl.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class medicoController : ControllerBase
    {
        // 1. Variável privada para o controle das tabelas
        private readonly ClinicaContext _context;

        // 2. Construtor para injetar o contexto
        public medicoController(ClinicaContext context)
        {
            _context = context;
        }

        [HttpPost("cadastroMedico")]
        public string cadastroMedico([FromBody] medicoModel medico)
        {
            // Adiciona o objeto na "planilha" de Médicos
            _context.Medicos.Add(medico);

            // Grava fisicamente no MySQL
            _context.SaveChanges();

            return $"Dr. {medico.Nome} cadastrado com sucesso!";
        }

        [HttpGet("ListarMedicos")]
        public List<medicoModel> listarMedicos()
        {

            return _context.Medicos.ToList();
        }

        [HttpPut("editarMedicos/{id}")]
        public string editarMedico([FromBody] medicoModel medicoEditado, string id)
        {
            var medico = _context.Medicos.FirstOrDefault(m => m.Crm == id);

            if (medico != null)
            {
                medico.Nome = medicoEditado.Nome;
                medico.Crm = medicoEditado.Crm;
                medico.DataNascimento = medicoEditado.DataNascimento;
                medico.Genero = medicoEditado.Genero;
                medico.Telefone = medicoEditado.Telefone;
                medico.Email = medicoEditado.Email;

                _context.Medicos.Update(medico);
                _context.SaveChanges();

                return $"Médico {medico.Nome}, CRM anterior {id} editado com sucesso!";
            }

            return "Médico não encontrado!";
        }

        [HttpDelete("excluirMedico/{id}")]
        public string excluirMedico(string id)
        {
            var medico = _context.Medicos.FirstOrDefault(m => m.Crm == id);

            if (medico != null)
            {
                _context.Medicos.Remove(medico);
                _context.SaveChanges();

                return $"Médico com o CRM: {id} deletado com sucesso!";
            }

            return "Médico não encontrado!";
        }
    }
}