using Desenhos.Application;
using Desenhos.Domain;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Desenhos.Infrastructure;

public sealed class RepositorioRevisoes(DesenhosDbContext contexto) : IRepositorioRevisoes
{
    public async Task<ResultadoEnvioRevisao> AdicionarAsync(Revisao revisao, CancellationToken cancelamento)
    {
        contexto.Revisoes.Add(revisao);

        try
        {
            await contexto.SaveChangesAsync(cancelamento);
            return ResultadoEnvioRevisao.Criada;
        }
        catch (DbUpdateException erro) when (erro.InnerException is SqlException { Number: 2601 or 547 })
        {
            contexto.Entry(revisao).State = EntityState.Detached;
            return ((SqlException)erro.InnerException).Number == 2601
                ? ResultadoEnvioRevisao.CodigoDuplicado
                : ResultadoEnvioRevisao.DesenhoInexistente;
        }
    }

    public async Task<ResultadoDecisaoRevisao> RegistrarDecisaoAsync(Guid desenhoId, Guid revisaoId,
        DecisaoRevisao decisao, DateTimeOffset instante, CancellationToken cancelamento)
    {
        var revisao = await contexto.Revisoes.SingleOrDefaultAsync(
            item => item.DesenhoId == desenhoId && item.Id == revisaoId, cancelamento);
        if (revisao is null)
            return ResultadoDecisaoRevisao.RevisaoInexistente;
        if (!revisao.TentarDecidir(decisao, instante))
            return ResultadoDecisaoRevisao.JaDecidida;

        try
        {
            await contexto.SaveChangesAsync(cancelamento);
            return ResultadoDecisaoRevisao.Registrada;
        }
        catch (DbUpdateConcurrencyException)
        {
            return ResultadoDecisaoRevisao.JaDecidida;
        }
    }

    public Task<List<Revisao>?> ListarHistoricoAsync(Guid desenhoId, CancellationToken cancelamento) =>
        contexto.Desenhos.AsNoTracking()
            .Where(desenho => desenho.Id == desenhoId)
            .Select(desenho => contexto.Revisoes.Where(revisao => revisao.DesenhoId == desenho.Id)
                .OrderByDescending(revisao => revisao.EnviadaEm)
                .ThenByDescending(revisao => revisao.Id)
                .ToList())
            .SingleOrDefaultAsync(cancelamento);

    public Task<Revisao?> BuscarVigenteAsync(Guid desenhoId, CancellationToken cancelamento) =>
        contexto.Revisoes.AsNoTracking()
            .Where(revisao => revisao.DesenhoId == desenhoId && revisao.Situacao == SituacaoRevisao.Aprovada)
            .OrderByDescending(revisao => revisao.DecididaEm)
            .ThenByDescending(revisao => revisao.EnviadaEm)
            .ThenByDescending(revisao => revisao.Id)
            .FirstOrDefaultAsync(cancelamento);

    public Task<Revisao?> BuscarAsync(Guid desenhoId, Guid revisaoId, CancellationToken cancelamento) =>
        contexto.Revisoes.AsNoTracking().SingleOrDefaultAsync(
            revisao => revisao.DesenhoId == desenhoId && revisao.Id == revisaoId, cancelamento);
}
