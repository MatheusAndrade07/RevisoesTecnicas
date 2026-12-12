using Desenhos.Domain;

namespace Desenhos.Application;

public enum ResultadoEnvioRevisao
{
    Criada,
    DesenhoInexistente,
    CodigoDuplicado
}

public enum ResultadoDecisaoRevisao
{
    Registrada,
    RevisaoInexistente,
    JaDecidida
}

public interface IRepositorioRevisoes
{
    Task<ResultadoEnvioRevisao> AdicionarAsync(Revisao revisao, CancellationToken cancelamento);
    Task<ResultadoDecisaoRevisao> RegistrarDecisaoAsync(Guid desenhoId, Guid revisaoId,
        DecisaoRevisao decisao, DateTimeOffset instante, CancellationToken cancelamento);
    Task<List<Revisao>?> ListarHistoricoAsync(Guid desenhoId, CancellationToken cancelamento);
    Task<Revisao?> BuscarVigenteAsync(Guid desenhoId, CancellationToken cancelamento);
    Task<Revisao?> BuscarAsync(Guid desenhoId, Guid revisaoId, CancellationToken cancelamento);
}
