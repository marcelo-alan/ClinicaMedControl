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
        public async Task<IActionResult> cadastroProntuario([FromBody] ProntuarioModel prontuario)
        {
            try
            {
                var pacienteEncontrado = await _context.Pacientes.FirstOrDefaultAsync(p => p.Cpf == prontuario.CpfPaciente);

                if (pacienteEncontrado == null)
                {
                    return NotFound("Erro: Não é possível criar prontuário para um paciente não cadastrado!");
                }

                _context.prontuario.Add(prontuario);
                pacienteEncontrado.Alergias = prontuario.AlergiasDetectadas ?? "Nenhuma";

                await _context.SaveChangesAsync();

                return Ok(new { message = "Prontuário salvo com sucesso!" });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("historico/{cpf}")]
        public async Task<ActionResult<IEnumerable<ProntuarioModel>>> listarHistoricoPaciente(string cpf)
        {
            try
            {
                var historico = await _context.prontuario
                    .Where(p => p.CpfPaciente == cpf)
                    .ToListAsync();

                return Ok(historico);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}