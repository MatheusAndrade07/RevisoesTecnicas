using Desenhos.Api.Seguranca;
using Microsoft.AspNetCore.Authorization;
using System.ComponentModel.DataAnnotations;
using Desenhos.Application;
using Desenhos.Domain;
using Microsoft.AspNetCore.Mvc;

namespace Desenhos.Api;

public sealed record CadastroDesenho(
    [Required, MaxLength(Desenho.LimiteCodigo)] string Codigo,
    [Required, MaxLength(Desenho.LimiteTitulo)] string Titulo);

public sealed record DesenhoResposta(Guid Id, string Codigo, string Titulo)
{
    public static DesenhoResposta De(Desenho desenho) => new(desenho.Id, desenho.Codigo, desenho.Titulo);
}

[ApiController]
[Route("api/desenhos")]
public sealed class DesenhosController(CadastrarDesenho cadastro, IRepositorioDesenhos repositorio) : ControllerBase
{
    [Authorize(Roles = ControleAcesso.Projetista)]
    [HttpPost]
    [ProducesResponseType<DesenhoResposta>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<DesenhoResposta>> Cadastrar(CadastroDesenho pedido, CancellationToken cancelamento)
    {
        var desenho = await cadastro.ExecutarAsync(pedido.Codigo, pedido.Titulo, cancelamento);
        if (desenho is null)
            return Problem(statusCode: StatusCodes.Status409Conflict, detail: "Já existe um desenho com esse código.");

        return CreatedAtAction(nameof(Consultar), new { id = desenho.Id }, DesenhoResposta.De(desenho));
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType<DesenhoResposta>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DesenhoResposta>> Consultar(Guid id, CancellationToken cancelamento)
    {
        var desenho = await repositorio.BuscarPorIdAsync(id, cancelamento);
        return desenho is null ? NotFound() : Ok(DesenhoResposta.De(desenho));
    }
}
