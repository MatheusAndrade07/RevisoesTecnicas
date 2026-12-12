using Desenhos.Application;
using Desenhos.Domain;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Desenhos.Infrastructure;

public sealed class RepositorioDesenhos(DesenhosDbContext contexto) : IRepositorioDesenhos
{
    public async Task<bool> TentarAdicionarAsync(Desenho desenho, CancellationToken cancelamento)
    {
        contexto.Desenhos.Add(desenho);

        try
        {
            await contexto.SaveChangesAsync(cancelamento);
            return true;
        }
        catch (DbUpdateException erro) when (erro.InnerException is SqlException { Number: 2601 })
        {
            contexto.Entry(desenho).State = EntityState.Detached;
            return false;
        }
    }

    public Task<Desenho?> BuscarPorIdAsync(Guid id, CancellationToken cancelamento) =>
        contexto.Desenhos.AsNoTracking().SingleOrDefaultAsync(desenho => desenho.Id == id, cancelamento);
}
