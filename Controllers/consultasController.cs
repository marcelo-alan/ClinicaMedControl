using clinicaMedControl.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace clinicaMedControl.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class consultasController : ControllerBase
    {
        public static List<ConsultaModel> listaConsulta = new List<ConsultaModel>();
        [HttpPost("cadastroConsulta")]
        public string cadastroConsulta([FromBody] ConsultaModel consulta)
        {
            if (!medicoController.listaMedico.Any(m => m.Crm == consulta.CrmMedico))
            {
                return "Erro: Médico não encontrado!";
            }
            if (!pacienteController.listaPaciente.Any(p => p.Cpf == consulta.CpfPaciente))
            {
                return "Erro: Paciente não encontrado!";
            }
            listaConsulta.Add(consulta);

            return $"Consulta agendada com sucesso para o paciente do CPF {consulta.CpfPaciente}!";
        }
    }
}
