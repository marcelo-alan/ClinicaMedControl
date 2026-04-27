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
        public async Task<IActionResult> cadastroConsulta([FromBody] ConsultaModel consulta)
        {
            try
            {
                var medicoExiste = await _context.Medicos.AnyAsync(m => m.Crm == consulta.CrmMedico);
                if (!medicoExiste)
                {
                    return NotFound("Erro: Médico não encontrado no banco de dados!");
                }

                var pacienteExiste = await _context.Pacientes.AnyAsync(p => p.Cpf == consulta.CpfPaciente);
                if (!pacienteExiste)
                {
                    return NotFound("Erro: Paciente não encontrado no banco de dados!");
                }

                _context.Consulta.Add(consulta);
                await _context.SaveChangesAsync();

                return Ok(new { message = $"Consulta agendada com sucesso para o paciente do CPF {consulta.CpfPaciente}!" });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("listarConsultas")]
        public async Task<IActionResult> listarConsultas()
        {
            try
            {
                var listaConsultas = await _context.Consulta.ToListAsync();
                return Ok(listaConsultas);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}