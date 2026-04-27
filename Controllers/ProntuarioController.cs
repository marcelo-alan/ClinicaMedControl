using clinicaMedControl.Data; 
using clinicaMedControl.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore; 

namespace clinicaMedControl.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class ProntuarioController : ControllerBase
    {
        private readonly ClinicaContext _context;

        public ProntuarioController(ClinicaContext context)
        {
            _context = context;
        }

        [HttpPost("cadastroProntuario")]
        public string cadastroProntuario([FromBody] ProntuarioModel prontuario)
        {
            var pacienteEncontrado = _context.Pacientes.FirstOrDefault(p => p.Cpf == prontuario.CpfPaciente);

            if (pacienteEncontrado != null)
            {
                _context.prontuario.Add(prontuario);

                pacienteEncontrado.Alergias = prontuario.AlergiasDetectadas ?? "Nenhuma";

                _context.SaveChanges();

                return "Prontuário salvo com sucesso!";
            }
            else
            {
                return "Erro: Não é possível criar prontuário para um paciente não cadastrado!";
            }
        }

        [HttpGet("historico/{cpf}")]
        public List<ProntuarioModel> listarHistoricoPaciente(string cpf)
        {
            var minhaPilhaDeResultados = _context.prontuario.Where(p => p.CpfPaciente == cpf).ToList();

            return minhaPilhaDeResultados;
        }
    }
}