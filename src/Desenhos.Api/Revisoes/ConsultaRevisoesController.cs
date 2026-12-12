using Desenhos.Application;
using Microsoft.AspNetCore.Mvc;

namespace Desenhos.Api;

[ApiController]
[Route("api/desenhos/{desenhoId:guid}/revisoes")]
public sealed class ConsultaRevisoesController(IRepositorioRevisoes repositorio) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<RevisaoResposta[]>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<RevisaoResposta[]>> ListarHistorico(Guid desenhoId, CancellationToken cancelamento)
    {
        var revisoes = await repositorio.ListarHistoricoAsync(desenhoId, cancelamento);
        return revisoes is null ? NotFound() : Ok(revisoes.Select(RevisaoResposta.De).ToArray());
    }

    [HttpGet("vigente")]
    [ProducesResponseType<RevisaoResposta>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<RevisaoResposta>> ConsultarVigente(Guid desenhoId, CancellationToken cancelamento)
    {
        var revisao = await repositorio.BuscarVigenteAsync(desenhoId, cancelamento);
        return revisao is null ? NotFound() : Ok(RevisaoResposta.De(revisao));
    }
}
