namespace Desenhos.Domain;

public sealed class DecisaoRevisao
{
    public const int LimiteMotivo = 500;

    public SituacaoRevisao Situacao { get; }
    public string? Motivo { get; }

    private DecisaoRevisao(SituacaoRevisao situacao, string? motivo)
    {
        Situacao = situacao;
        Motivo = motivo;
    }

    public static DecisaoRevisao Aprovar() => new(SituacaoRevisao.Aprovada, null);

    public static DecisaoRevisao Rejeitar(string motivo)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(motivo);
        motivo = motivo.Trim();
        if (motivo.Length > LimiteMotivo)
            throw new ArgumentException($"O motivo deve ter até {LimiteMotivo} caracteres.", nameof(motivo));

        return new(SituacaoRevisao.Rejeitada, motivo);
    }
}
