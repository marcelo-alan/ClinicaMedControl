using clinicaMedControl.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace clinicaMedControl.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class ProntuarioController : ControllerBase
    {
        public static List<ProntuarioModel> listaprontuario = new List<ProntuarioModel>();
        [HttpPost("cadastroProntuario")]
        public string cadastroProntuario([FromBody] ProntuarioModel prontuario)
        {
            var pacienteEncontrado = pacienteController.listaPaciente.FirstOrDefault(p => p.Cpf == prontuario.CpfPaciente);

            if (pacienteEncontrado != null)
            {
                listaprontuario.Add(prontuario); 
                pacienteEncontrado.Alergias = prontuario.AlergiasDetectadas ?? "Nenhuma";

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
            var minhaPilhaDeResultados = listaprontuario.Where(p => p.CpfPaciente == cpf).ToList();

            return minhaPilhaDeResultados;
        }

    }
}
