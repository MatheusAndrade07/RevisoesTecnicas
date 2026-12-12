using Desenhos.Domain;

namespace Desenhos.Application;

public sealed class CadastrarDesenho(IRepositorioDesenhos repositorio)
{
    public async Task<Desenho?> ExecutarAsync(string codigo, string titulo, CancellationToken cancelamento)
    {
        var desenho = new Desenho(codigo, titulo);
        var cadastrado = await repositorio.TentarAdicionarAsync(desenho, cancelamento);
        return cadastrado ? desenho : null;
    }
}
