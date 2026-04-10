using clinicaMedControl.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace clinicaMedControl.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class pacienteController : ControllerBase
    {
        public static List<PacienteModel> listaPaciente = new List<PacienteModel>();
        [HttpPost("cadastropaciente")]
        public string cadastroPaciente([FromBody] PacienteModel paciente)
        {
            listaPaciente.Add(paciente);
            return $"Paciente {paciente.Nome} cadastrado com sucesso!";

        }
        [HttpGet("ListarPaciente")]
        public List<PacienteModel> listarPaciente()
        {
            return listaPaciente;
        }
        [HttpPut("editarPaciente")]
        public string editarPaciente([FromBody] PacienteModel PacienteEditado, string id)
        {
            foreach (var paciente in listaPaciente)
            {
                if (paciente.Cpf == id)
                {
                    paciente.Nome = PacienteEditado.Nome;
                    paciente.Cpf = PacienteEditado.Cpf;
                    paciente.DataNascimento = PacienteEditado.DataNascimento;
                    paciente.Genero = PacienteEditado.Genero;
                    paciente.Telefone = PacienteEditado.Telefone;
                    paciente.Endereco = PacienteEditado.Endereco;
                    paciente.Prioridade = PacienteEditado.Prioridade;
                    return $"Paciente {paciente.Nome}, Cpf anterior {id} editado com sucesso!";
                }
            }
            return "Paciente não encontrado!";
        }
        [HttpDelete("excluirPaciente/{id}")]
        public string excluirPaciente(string id)
        {
            foreach(var paciente in listaPaciente)
            {
                if(paciente.Cpf == id)
                {
                    listaPaciente.Remove(paciente);
                    return $"Paciente com o Cpf: {id} deletado com sucesso!";
                }
            }
            return "Paciente não encontrado";
        }
    } 
}
