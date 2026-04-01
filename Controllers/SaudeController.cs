using clinicaMedControl.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace clinicaMedControl.Controllers
{
    [ApiController]

    [Route("[controller]")]

    public class SaudeController : Controller
    {
        [HttpGet("retornoCasa")]

        public string casa()

        {
            return "casa";

        }

        [HttpGet("nomePaciente")]


        public string paciente()

        {

            string nome = "Marcelo Alan";

            return "Paciente: " + nome;

        }

        [HttpGet("ListaPaciente")]
        public List<string> ListaNome()
        {
            List<string> ListaPaciente = new List<string>();
            ListaPaciente = ["Marcelo", "Carlos" , "Pedro"];
            return ListaPaciente;
        }
        [HttpGet("pacientes")]
        public List<Paciente> listaPaciente()
        {
            Paciente novoPaciente = new Paciente("Marcelo alan" ,"20120010", DateOnly.Parse("14-02-2001"), "Masculino", "Vermelha"); 
            List<Paciente> listaPaciente = new List<Paciente>(); 
            listaPaciente.Add(novoPaciente); novoPaciente = new Paciente("Carlos","01676321", DateOnly.Parse("2006-01-29"), "Masculino","Verde"); 
            listaPaciente.Add(novoPaciente); 
            return listaPaciente;
        }






    }
}
