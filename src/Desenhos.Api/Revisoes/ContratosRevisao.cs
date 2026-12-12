using System.ComponentModel.DataAnnotations;
using Desenhos.Domain;

namespace Desenhos.Api;

public sealed record EnvioRevisao([Required, MaxLength(Revisao.LimiteCodigo)] string Codigo);

public sealed record RejeicaoRevisao([Required, MaxLength(DecisaoRevisao.LimiteMotivo)] string Motivo);

public sealed record RevisaoResposta(Guid Id, Guid DesenhoId, string Codigo, DateTimeOffset EnviadaEm,
    string Situacao, DateTimeOffset? DecididaEm, string? MotivoRejeicao)
{
    public static RevisaoResposta De(Revisao revisao) =>
        new(revisao.Id, revisao.DesenhoId, revisao.Codigo, revisao.EnviadaEm, revisao.Situacao.ToString(),
            revisao.DecididaEm, revisao.MotivoRejeicao);
}
