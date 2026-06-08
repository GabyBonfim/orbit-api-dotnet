using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Orbit.Api.Data;
using Orbit.Api.Dtos;
using Orbit.Api.Mappings;
using Orbit.Api.Models;

namespace Orbit.Api.Controllers;

[ApiController]
[Route("api/astronautas")]
public class AstronautasController : ControllerBase
{
    private readonly OrbitDbContext _context;

    public AstronautasController(OrbitDbContext context)
    {
        _context = context;
    }

    // ==========================================
    // 🌌 NOVOS ENDPOINTS: SISTEMA DE AUTENTICAÇÃO
    // ==========================================

    [HttpPost("registrar")]
    public async Task<ActionResult<AuthResponse>> Registrar(RegistroRequest request, CancellationToken cancellationToken)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Senha) || string.IsNullOrWhiteSpace(request.Nome))
            {
                return BadRequest(new AuthResponse(false, "Todos os campos são obrigatórios.", null, null));
            }

            // Verifica na tabela de Astronautas se o e-mail já existe
            var emailExiste = await _context.Astronautas
                .AnyAsync(a => a.Email != null && a.Email.ToLower() == request.Email.ToLower(), cancellationToken);

            if (emailExiste)
            {
                return BadRequest(new AuthResponse(false, "Este e-mail de tripulante já está cadastrado.", null, null));
            }

            var novoAstronauta = new Astronauta
            {
                Nome = request.Nome.Trim(),
                Funcao = "Tripulante",
                Email = request.Email.Trim().ToLower(),
                Senha = request.Senha.Trim(),
                Fadiga = 0,
                Hidratacao = 100,
                Oxigenacao = 98,
                TemperaturaCorporal = 36.5m
            };

            _context.Astronautas.Add(novoAstronauta);
            await _context.SaveChangesAsync(cancellationToken);

            return Ok(new AuthResponse(true, "Tripulante registrado com sucesso!", novoAstronauta.Nome, novoAstronauta.Email));
        }
        catch (Exception ex)
        {
            return StatusCode(500, new AuthResponse(false, $"Erro interno no servidor: {ex.Message}", null, null));
        }
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login(LoginRequest request, CancellationToken cancellationToken)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Senha))
            {
                return BadRequest(new AuthResponse(false, "E-mail e senha são obrigatórios.", null, null));
            }

            var usuario = await _context.Astronautas
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.Email != null && a.Email.ToLower() == request.Email.ToLower(), cancellationToken);

            if (usuario is null || usuario.Senha != request.Senha)
            {
                return Unauthorized(new AuthResponse(false, "Credenciais espaciais inválidas.", null, null));
            }

            return Ok(new AuthResponse(true, "Acesso autorizado!", usuario.Nome, usuario.Email, usuario.Id, usuario.Funcao));
        }
        catch (Exception ex)
        {
            return StatusCode(500, new AuthResponse(false, $"Erro no banco ao logar: {ex.Message}", null, null));
        }
    }

    // ==========================================
    // 🚀 ENDPOINTS ORIGINAIS DE GERENCIAMENTO
    // ==========================================

    [HttpGet]
    public async Task<ActionResult<IEnumerable<AstronautaResponse>>> GetAll(CancellationToken cancellationToken)
    {
        var astronautas = await _context.Astronautas.AsNoTracking().OrderBy(item => item.Nome).ToListAsync(cancellationToken);
        return Ok(astronautas.Select(item => item.ToResponse()));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<AstronautaResponse>> GetById(int id, CancellationToken cancellationToken)
    {
        var astronauta = await _context.Astronautas.AsNoTracking().FirstOrDefaultAsync(item => item.Id == id, cancellationToken);
        return astronauta is null ? NotFound() : Ok(astronauta.ToResponse());
    }

    [HttpPost]
    public async Task<ActionResult<AstronautaResponse>> Create(AstronautaRequest request, CancellationToken cancellationToken)
    {
        var astronauta = new Astronauta();
        ApplyRequest(astronauta, request);

        _context.Astronautas.Add(astronauta);
        await _context.SaveChangesAsync(cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = astronauta.Id }, astronauta.ToResponse());
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<AstronautaResponse>> Update(int id, AstronautaRequest request, CancellationToken cancellationToken)
    {
        var astronauta = await _context.Astronautas.FirstOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (astronauta is null)
        {
            return NotFound();
        }

        ApplyRequest(astronauta, request);
        await _context.SaveChangesAsync(cancellationToken);

        return Ok(astronauta.ToResponse());
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var astronauta = await _context.Astronautas.FirstOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (astronauta is null)
        {
            return NotFound();
        }

        var vinculado = await _context.MissoesAstronautas.AnyAsync(item => item.AstronautaId == id, cancellationToken);
        if (vinculado)
        {
            return Conflict("Nao e possivel excluir astronauta vinculado a uma missao.");
        }

        _context.Astronautas.Remove(astronauta);
        await _context.SaveChangesAsync(cancellationToken);

        return NoContent();
    }

    private static void ApplyRequest(Astronauta astronauta, AstronautaRequest request)
    {
        astronauta.Nome = request.Nome.Trim();
        astronauta.Funcao = request.Funcao.Trim();
        astronauta.Fadiga = request.Fadiga;
        astronauta.Hidratacao = request.Hidratacao;
        astronauta.Oxigenacao = request.Oxigenacao;
        astronauta.TemperaturaCorporal = request.TemperaturaCorporal;
    }
}