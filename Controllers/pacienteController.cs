using clinicaMedControl.Data; 
using clinicaMedControl.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore; 

namespace clinicaMedControl.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class pacienteController : ControllerBase
    {
        private readonly ClinicaContext _context;

        public pacienteController(ClinicaContext context)
        {
            _context = context;
        }

        [HttpPost("cadastropaciente")]
        public string cadastroPaciente([FromBody] PacienteModel paciente)
        {
            _context.Pacientes.Add(paciente);

            _context.SaveChanges();

            return $"Paciente {paciente.Nome} cadastrado com sucesso!";
        }

        [HttpGet("ListarPaciente")]
        public List<PacienteModel> listarPaciente()
        {
            return _context.Pacientes.ToList();
        }

        [HttpPut("editarPaciente/{id}")]
        public string editarPaciente([FromBody] PacienteModel PacienteEditado, string id)
        {
            var paciente = _context.Pacientes.FirstOrDefault(p => p.Cpf == id);

            if (paciente != null)
            {
                paciente.Nome = PacienteEditado.Nome;
                paciente.Cpf = PacienteEditado.Cpf;
                paciente.DataNascimento = PacienteEditado.DataNascimento;
                paciente.Genero = PacienteEditado.Genero;
                paciente.Telefone = PacienteEditado.Telefone;
                paciente.Email = PacienteEditado.Email;
                paciente.Prioridade = PacienteEditado.Prioridade;

                _context.Pacientes.Update(paciente);
                _context.SaveChanges();

                return $"Paciente {paciente.Nome}, Cpf anterior {id} editado com sucesso!";
            }
            return "Paciente não encontrado!";
        }

        [HttpDelete("excluirPaciente/{id}")]
        public string excluirPaciente(string id)
        { 
            var paciente = _context.Pacientes.FirstOrDefault(p => p.Cpf == id);

            if (paciente != null)
            {
                _context.Pacientes.Remove(paciente);
                _context.SaveChanges();

                return $"Paciente com o Cpf: {id} deletado com sucesso!";
            }
            return "Paciente não encontrado";
        }
    }
}