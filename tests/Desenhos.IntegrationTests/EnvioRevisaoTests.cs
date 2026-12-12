using System.Net;
using System.Net.Http.Json;
using Desenhos.Api;
using Xunit;

namespace Desenhos.IntegrationTests;

public sealed class EnvioRevisaoTests
{
    [Fact]
    public async Task RevisaoFicaEmAnaliseEPodeSerConsultadaSomenteNoDesenhoDeOrigem()
    {
        await using var api = new ApiDeTeste();
        await api.CriarBancoAsync();
        using var cliente = api.CriarCliente("Projetista");
        var primeiro = await CadastrarDesenhoAsync(cliente, "EST-001");
        var segundo = await CadastrarDesenhoAsync(cliente, "EST-002");
        var pedido = new EnvioRevisao(" a ");

        using var envio = await cliente.PostAsJsonAsync($"{primeiro}/revisoes", pedido);
        Assert.Equal(HttpStatusCode.Created, envio.StatusCode);
        Assert.NotNull(envio.Headers.Location);
        var revisao = await cliente.GetFromJsonAsync<RevisaoResposta>(envio.Headers.Location);
        Assert.NotNull(revisao);
        Assert.Equal("A", revisao.Codigo);
        Assert.Equal("EmAnalise", revisao.Situacao);
        Assert.EndsWith(revisao.DesenhoId.ToString(), primeiro.AbsolutePath);
        Assert.NotEqual(default, revisao.EnviadaEm);

        using var consultaEmOutroDesenho = await cliente.GetAsync($"{segundo}/revisoes/{revisao.Id}");
        Assert.Equal(HttpStatusCode.NotFound, consultaEmOutroDesenho.StatusCode);
        using var envioEmOutroDesenho = await cliente.PostAsJsonAsync($"{segundo}/revisoes", pedido);
        Assert.Equal(HttpStatusCode.Created, envioEmOutroDesenho.StatusCode);
    }

    [Fact]
    public async Task EnviosSimultaneosComMesmoCodigoNoMesmoDesenhoRetornamUmConflito()
    {
        await using var api = new ApiDeTeste();
        await api.CriarBancoAsync();
        using var cliente = api.CriarCliente("Projetista");
        var desenho = await CadastrarDesenhoAsync(cliente, "EST-001");

        var respostas = await Task.WhenAll(
            cliente.PostAsJsonAsync($"{desenho}/revisoes", new EnvioRevisao("A")),
            cliente.PostAsJsonAsync($"{desenho}/revisoes", new EnvioRevisao("a")));

        Assert.Single(respostas, resposta => resposta.StatusCode == HttpStatusCode.Created);
        Assert.Single(respostas, resposta => resposta.StatusCode == HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task EnvioExigeDesenhoExistenteECodigoPreenchido()
    {
        await using var api = new ApiDeTeste();
        await api.CriarBancoAsync();
        using var cliente = api.CriarCliente("Projetista");
        var endereco = $"/api/desenhos/{Guid.NewGuid()}/revisoes";

        using var semDesenho = await cliente.PostAsJsonAsync(endereco, new EnvioRevisao("A"));
        using var semCodigo = await cliente.PostAsJsonAsync(endereco, new EnvioRevisao(" "));

        Assert.Equal(HttpStatusCode.NotFound, semDesenho.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, semCodigo.StatusCode);
    }

    private static async Task<Uri> CadastrarDesenhoAsync(HttpClient cliente, string codigo)
    {
        using var resposta = await cliente.PostAsJsonAsync("/api/desenhos", new CadastroDesenho(codigo, "Planta"));
        Assert.Equal(HttpStatusCode.Created, resposta.StatusCode);
        Assert.NotNull(resposta.Headers.Location);
        return resposta.Headers.Location;
    }
}
