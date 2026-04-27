using clinicaMedControl.Models;
using Microsoft.EntityFrameworkCore;

namespace clinicaMedControl.Data
{
    public class ClinicaContext : DbContext
    {
        public ClinicaContext(DbContextOptions<ClinicaContext> options) : base(options)
            {

            }
        public DbSet<PacienteModel> Pacientes { get; set; }
        public DbSet<medicoModel> Medicos { get; set; }
        public DbSet<ConsultaModel> Consulta { get; set; }
        public DbSet<ProntuarioModel> prontuario { get; set; }

    }
}
