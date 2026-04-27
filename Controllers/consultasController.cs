using clinicaMedControl.Data; 
using clinicaMedControl.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore; 

namespace clinicaMedControl.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class consultasController : ControllerBase
    {
        private readonly ClinicaContext _context;

        public consultasController(ClinicaContext context)
        {
            _context = context;
        }

        [HttpPost("cadastroConsulta")]
        public string cadastroConsulta([FromBody] ConsultaModel consulta)
        {
            if (!_context.Medicos.Any(m => m.Crm == consulta.CrmMedico))
            {
                return "Erro: Médico não encontrado no banco de dados!";
            }

            if (!_context.Pacientes.Any(p => p.Cpf == consulta.CpfPaciente))
            {
                return "Erro: Paciente não encontrado no banco de dados!";
            }

            _context.Consulta.Add(consulta);

            _context.SaveChanges();

            return $"Consulta agendada com sucesso para o paciente do CPF {consulta.CpfPaciente}!";
        }

        [HttpGet("listarConsultas")]
        public List<ConsultaModel> listarConsultas()
        {
            return _context.Consulta.ToList();
        }
    }
}