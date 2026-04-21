using AtendimentoAPI.Context;
using AtendimentoAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;

[ApiController]
[Route("api/[controller]")]
public class TriagemController : ControllerBase
{
    private readonly AtendimentoContext _context;

    public TriagemController(AtendimentoContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<IActionResult> SalvarTriagem([FromBody] Triagem request)
    {
        var atendimento = await _context.Atendimentos.FindAsync(request.AtendimentoId);
        if (atendimento == null) return NotFound();

        var triagem = new Triagem
        {
            AtendimentoId = request.AtendimentoId,
            Sintomas = request.Sintomas,
            PressaoArterial = request.PressaoArterial,
            Peso = request.Peso,
            Altura = request.Altura,
            Especialidade = request.Especialidade
        };

        _context.Triagens.Add(triagem);

        // Atualizar status do atendimento
        atendimento.Status = "Finalizado";
        await _context.SaveChangesAsync();

        return Ok();
    }


    [HttpGet("listarAtendimentosDia")]
    public async Task<IActionResult> ListarAtendimentosDia()
    {
        var hoje = DateTime.Today;
        var atendimentos = await _context.Atendimentos
            .Where(a => a.DataHoraChegada.Date == hoje)
            .Include(a => a.Triagem)
            .Include(a => a.Paciente)
            .ToListAsync();

        return Ok(atendimentos);
    }
}
