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
        public async Task<IActionResult> cadastroPaciente([FromBody] PacienteModel paciente)
        {
            try
            {
                _context.Pacientes.Add(paciente);

                _context.SaveChanges();

                return Created();
            }
            catch (Exception ex)
            {
                return BadRequest("Erro Inesperado: " + ex.Message);
            }
        }

        [HttpGet("ListarPaciente")]
        public List<PacienteModel> listarPaciente()
        {
            return _context.Pacientes.ToList();
        }

        [HttpPut("editarPaciente/{cpf}")]
        public async Task<IActionResult> editarPaciente([FromBody] PacienteModel pacienteEditado, string cpf)
        {
            if (cpf != pacienteEditado.Cpf)
            {
                return BadRequest("O CPF da URL não coincide com o CPF do objeto.");
            }

            try
            {
                _context.Pacientes.Update(pacienteEditado);
                await _context.SaveChangesAsync();
                return Ok(pacienteEditado);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("excluirPaciente/{id}")]
        public async Task<IActionResult> excluirPaciente(string id)
        {
            try
            {
                var paciente = await _context.Pacientes.FirstOrDefaultAsync(p => p.Cpf == id);
                if (paciente == null) return NotFound();

                _context.Pacientes.Remove(paciente);
                await _context.SaveChangesAsync();
                return Ok(new { message = "Removido com sucesso" });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}