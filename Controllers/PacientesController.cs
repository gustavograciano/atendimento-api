using AtendimentoAPI.Context;
using AtendimentoAPI.Models;
using Microsoft.AspNetCore.Mvc;
using System;

[ApiController]
[Route("api/[controller]")]
public class PacienteController : ControllerBase
{
    private readonly AtendimentoContext _context;

    public PacienteController(AtendimentoContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<IActionResult> CadastrarPaciente([FromBody] Paciente paciente)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            _context.Pacientes.Add(paciente);
            await _context.SaveChangesAsync();

            // Gerar atendimento automático
            var atendimento = new Atendimento
            {
                NumeroSequencial = _context.Atendimentos.Count() + 1,
                PacienteID = paciente.Id,
                DataHoraChegada = DateTime.Now,
                Status = "Aguardando Triagem"
            };

            _context.Atendimentos.Add(atendimento);
            await _context.SaveChangesAsync();

            return Ok(new { atendimentoID = atendimento.ID });
        }
        catch (Exception ex)
        {
            // Log the exception (e.g., to a file or logging system)
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }

}
