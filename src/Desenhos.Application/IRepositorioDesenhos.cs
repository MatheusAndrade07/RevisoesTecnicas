using Desenhos.Domain;

namespace Desenhos.Application;

public interface IRepositorioDesenhos
{
    Task<bool> TentarAdicionarAsync(Desenho desenho, CancellationToken cancelamento);
    Task<Desenho?> BuscarPorIdAsync(Guid id, CancellationToken cancelamento);
}
