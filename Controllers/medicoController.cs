using clinicaMedControl.Data;
using clinicaMedControl.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace clinicaMedControl.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class medicoController : ControllerBase
    {
        private readonly ClinicaContext _context;

        public medicoController(ClinicaContext context)
        {
            _context = context;
        }

        [HttpPost("cadastroMedico")]
        public async Task<IActionResult> cadastroMedico([FromBody] medicoModel medico)
        {
            try
            {
                _context.Medicos.Add(medico);
                await _context.SaveChangesAsync();
                return Ok(medico);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("ListarMedicos")]
        public async Task<ActionResult<IEnumerable<medicoModel>>> listarMedicos()
        {
            return await _context.Medicos.ToListAsync();
        }

        [HttpPut("editarMedicos/{id}")]
        public async Task<IActionResult> editarMedico([FromBody] medicoModel medicoEditado, string id)
        {
            if (id != medicoEditado.Crm)
            {
                return BadRequest("O CRM da URL não coincide com o CRM do objeto.");
            }

            try
            {
                _context.Medicos.Update(medicoEditado);
                await _context.SaveChangesAsync();
                return Ok(medicoEditado);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("excluirMedico/{id}")]
        public async Task<IActionResult> excluirMedico(string id)
        {
            try
            {
                var medico = await _context.Medicos.FirstOrDefaultAsync(m => m.Crm == id);
                if (medico == null) return NotFound("Médico não encontrado!");

                _context.Medicos.Remove(medico);
                await _context.SaveChangesAsync();
                return Ok(new { message = $"Médico com o CRM: {id} deletado com sucesso!" });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}