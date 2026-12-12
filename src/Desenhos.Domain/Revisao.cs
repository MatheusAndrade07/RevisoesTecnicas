namespace Desenhos.Domain;

public enum SituacaoRevisao
{
    EmAnalise,
    Aprovada,
    Rejeitada
}

public sealed class Revisao
{
    public const int LimiteCodigo = 20;

    public Guid Id { get; private set; }
    public Guid DesenhoId { get; private set; }
    public string Codigo { get; private set; }
    public DateTimeOffset EnviadaEm { get; private set; }
    public SituacaoRevisao Situacao { get; private set; }

    public DateTimeOffset? DecididaEm { get; private set; }
    public string? MotivoRejeicao { get; private set; }

    public bool TentarDecidir(DecisaoRevisao decisao, DateTimeOffset instante)
    {
        if (Situacao != SituacaoRevisao.EmAnalise)
            return false;

        Situacao = decisao.Situacao;
        MotivoRejeicao = decisao.Motivo;
        DecididaEm = instante.ToUniversalTime();
        return true;
    }

    public Revisao(Guid desenhoId, string codigo, DateTimeOffset enviadaEm)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(codigo);
        Codigo = codigo.Trim().ToUpperInvariant();

        if (Codigo.Length > LimiteCodigo)
            throw new ArgumentException($"O código deve ter até {LimiteCodigo} caracteres.", nameof(codigo));

        Id = Guid.NewGuid();
        DesenhoId = desenhoId;
        EnviadaEm = enviadaEm.ToUniversalTime();
        Situacao = SituacaoRevisao.EmAnalise;
    }
}
