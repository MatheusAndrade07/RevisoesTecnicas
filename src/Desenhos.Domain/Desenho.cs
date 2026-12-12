namespace Desenhos.Domain;

public sealed class Desenho
{
    public const int LimiteCodigo = 40;
    public const int LimiteTitulo = 160;

    public Guid Id { get; private set; }
    public string Codigo { get; private set; }
    public string Titulo { get; private set; }

    public Desenho(string codigo, string titulo)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(codigo);
        ArgumentException.ThrowIfNullOrWhiteSpace(titulo);

        Codigo = codigo.Trim().ToUpperInvariant();
        Titulo = titulo.Trim();

        if (Codigo.Length > LimiteCodigo)
            throw new ArgumentException($"O código deve ter até {LimiteCodigo} caracteres.", nameof(codigo));

        if (Titulo.Length > LimiteTitulo)
            throw new ArgumentException($"O título deve ter até {LimiteTitulo} caracteres.", nameof(titulo));

        Id = Guid.NewGuid();
    }
}
