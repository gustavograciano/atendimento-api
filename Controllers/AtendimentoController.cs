using AtendimentoAPI.Context;
using AtendimentoAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

[ApiController]
[Route("api/[controller]")]
public class AtendimentoController : ControllerBase
{
    private readonly AtendimentoContext _context;

    public AtendimentoController(AtendimentoContext context)
    {
        _context = context;
    }

    [HttpGet("aguardando-triagem")]
    public async Task<IActionResult> GetAtendimentosAguardandoTriagem()
    {
        var atendimentos = await _context.Atendimentos
            .Where(a => a.Status == "Aguardando Triagem")
            .Select(a => new
            {
                a.ID,
                a.NumeroSequencial,
                a.DataHoraChegada,
                Paciente = new
                {
                    a.Paciente.Nome,
                    a.Paciente.Telefone,
                    a.Paciente.Sexo,
                    a.Paciente.Email
                }
            })
            .ToListAsync();

        return Ok(atendimentos);
    }

    [HttpPost("triagem/{atendimentoId}")]
    public async Task<IActionResult> RealizarTriagem(int atendimentoId, [FromBody] Triagem triagem)
    {
        var atendimento = await _context.Atendimentos.FindAsync(atendimentoId);
        if (atendimento == null || atendimento.Status != "Aguardando Triagem")
        {
            return NotFound("Atendimento não encontrado ou já processado.");
        }

        atendimento.Status = "Triagem Concluída";
        _context.Triagens.Add(triagem);
        await _context.SaveChangesAsync();

        return Ok();
    }
}
