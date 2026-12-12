using Desenhos.Api.Seguranca;
using Microsoft.AspNetCore.Authorization;
using Desenhos.Application;
using Desenhos.Domain;
using Microsoft.AspNetCore.Mvc;

namespace Desenhos.Api;

[ApiController]
[Route("api/desenhos/{desenhoId:guid}/revisoes")]
public sealed class RevisoesController(IRepositorioRevisoes repositorio, TimeProvider relogio) : ControllerBase
{
    [Authorize(Roles = ControleAcesso.Projetista)]
    [HttpPost]
    [ProducesResponseType<RevisaoResposta>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<RevisaoResposta>> Enviar(Guid desenhoId, EnvioRevisao pedido, CancellationToken cancelamento)
    {
        var revisao = new Revisao(desenhoId, pedido.Codigo, relogio.GetUtcNow());
        var resultado = await repositorio.AdicionarAsync(revisao, cancelamento);

        return resultado switch
        {
            ResultadoEnvioRevisao.Criada => CreatedAtAction(nameof(Consultar),
                new { desenhoId, revisaoId = revisao.Id }, RevisaoResposta.De(revisao)),
            ResultadoEnvioRevisao.DesenhoInexistente => NotFound(),
            ResultadoEnvioRevisao.CodigoDuplicado => Problem(statusCode: StatusCodes.Status409Conflict,
                detail: "Este desenho já possui uma revisão com esse código."),
            _ => throw new InvalidOperationException("Resultado de envio de revisão desconhecido.")
        };
    }

    [Authorize(Roles = ControleAcesso.Revisor)]
    [HttpPost("{revisaoId:guid}/aprovacao")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public Task<IActionResult> Aprovar(Guid desenhoId, Guid revisaoId, CancellationToken cancelamento) =>
        RegistrarDecisao(desenhoId, revisaoId, DecisaoRevisao.Aprovar(), cancelamento);

    [Authorize(Roles = ControleAcesso.Revisor)]
    [HttpPost("{revisaoId:guid}/rejeicao")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public Task<IActionResult> Rejeitar(Guid desenhoId, Guid revisaoId, RejeicaoRevisao pedido, CancellationToken cancelamento) =>
        RegistrarDecisao(desenhoId, revisaoId, DecisaoRevisao.Rejeitar(pedido.Motivo), cancelamento);

    private async Task<IActionResult> RegistrarDecisao(Guid desenhoId, Guid revisaoId, DecisaoRevisao decisao,
        CancellationToken cancelamento)
    {
        var resultado = await repositorio.RegistrarDecisaoAsync(desenhoId, revisaoId, decisao, relogio.GetUtcNow(), cancelamento);
        return resultado switch
        {
            ResultadoDecisaoRevisao.Registrada => NoContent(),
            ResultadoDecisaoRevisao.RevisaoInexistente => NotFound(),
            ResultadoDecisaoRevisao.JaDecidida => Problem(statusCode: StatusCodes.Status409Conflict,
                detail: "A revisão já recebeu uma decisão."),
            _ => throw new InvalidOperationException("Resultado de decisão desconhecido.")
        };
    }

    [HttpGet("{revisaoId:guid}")]
    [ProducesResponseType<RevisaoResposta>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<RevisaoResposta>> Consultar(Guid desenhoId, Guid revisaoId, CancellationToken cancelamento)
    {
        var revisao = await repositorio.BuscarAsync(desenhoId, revisaoId, cancelamento);
        return revisao is null ? NotFound() : Ok(RevisaoResposta.De(revisao));
    }
}
