                            using clinicaMedControl.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace clinicaMedControl.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class medicoController : ControllerBase
    {
        public static List<medicoModel> listaMedico = new List<medicoModel>();
        [HttpPost("cadastroMedico")]
        public string cadastroMedico([FromBody] medicoModel medico)
        {
            listaMedico.Add(medico);
            return $"Dr. {medico.Nome} cadastro com sucesso!";

        }
        [HttpGet("ListarMedicos")]
        public List<medicoModel> listarMedicos()
        {
            return listaMedico;
        }
        [HttpPut("editarMedicos/{id}")]
        public string editarMedico([FromBody] medicoModel medicoEditado, string id)
        {
            foreach (var medico in listaMedico)
            {
                if (medico.Crm == id)
                {
                    medico.Nome = medicoEditado.Nome;
                    medico.Crm = medicoEditado.Crm;
                    medico.DataNascimento = medicoEditado.DataNascimento;
                    medico.Genero = medicoEditado.Genero;
                    medico.Telefone = medicoEditado.Telefone;
                    medico.Endereco = medicoEditado.Endereco;
                    return $"Medico {medico.Nome}, Cpf anterior {id} editado com sucesso!";
                }
            }
            return "Medico não encontrado!";
        }
        [HttpDelete("excluirMedico/{id}")]
        public string excluirPaciente(string id)
        {
            foreach (var medico in listaMedico)
            {
                if (medico.Crm == id)
                {
                    listaMedico.Remove(medico);
                    return $"Medico com o Crm: {id} deltado com sucesso!";
                }
            }
            return "Medico não encontrado!";
        }
    }
}
