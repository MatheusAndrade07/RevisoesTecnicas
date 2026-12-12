using Desenhos.Domain;
using Xunit;

namespace Desenhos.UnitTests;

public sealed class DesenhoTests
{
    [Fact]
    public void CadastroNormalizaCodigoEPreservaTitulo()
    {
        var desenho = new Desenho("  est-001 ", " Planta do térreo ");

        Assert.Equal("EST-001", desenho.Codigo);
        Assert.Equal("Planta do térreo", desenho.Titulo);
        Assert.NotEqual(Guid.Empty, desenho.Id);
    }

    [Theory]
    [InlineData("", "Planta")]
    [InlineData("EST-001", " ")]
    public void CadastroRecusaCampoObrigatorioEmBranco(string codigo, string titulo)
    {
        Assert.ThrowsAny<ArgumentException>(() => new Desenho(codigo, titulo));
    }

    [Fact]
    public void CadastroRecusaCodigoOuTituloAcimaDoLimite()
    {
        Assert.Throws<ArgumentException>(() => new Desenho(new string('A', 41), "Planta"));
        Assert.Throws<ArgumentException>(() => new Desenho("EST-001", new string('A', 161)));
    }
}
