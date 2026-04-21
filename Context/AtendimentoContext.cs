using AtendimentoAPI.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace AtendimentoAPI.Context
{
    public class AtendimentoContext : DbContext
    {
        public AtendimentoContext(DbContextOptions<AtendimentoContext> options) : base(options) { }

        public DbSet<Paciente> Pacientes { get; set; }
        public DbSet<Atendimento> Atendimentos { get; set; }
        public DbSet<Triagem> Triagens { get; set; }
    }
}
