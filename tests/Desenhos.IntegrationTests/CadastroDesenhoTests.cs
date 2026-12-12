using System.Net;
using System.Net.Http.Json;
using Desenhos.Api;
using Xunit;

namespace Desenhos.IntegrationTests;

public sealed class CadastroDesenhoTests
{
    [Fact]
    public async Task CadastroPermiteConsultarPeloEnderecoRetornado()
    {
        await using var api = new ApiDeTeste();
        await api.CriarBancoAsync();
        using var cliente = api.CriarCliente("Projetista");
        var pedido = new CadastroDesenho("est-001", "Planta do térreo");

        using var cadastro = await cliente.PostAsJsonAsync("/api/desenhos", pedido);
        Assert.Equal(HttpStatusCode.Created, cadastro.StatusCode);
        Assert.NotNull(cadastro.Headers.Location);

        var resposta = await cadastro.Content.ReadFromJsonAsync<DesenhoResposta>();
        var consulta = await cliente.GetFromJsonAsync<DesenhoResposta>(cadastro.Headers.Location);
        Assert.NotNull(consulta);
        Assert.Equal(resposta, consulta);
        Assert.Equal("EST-001", consulta.Codigo);
        Assert.Equal(pedido.Titulo, consulta.Titulo);
    }

    [Fact]
    public async Task CadastrosSimultaneosComMesmoCodigoCriamApenasUmDesenho()
    {
        await using var api = new ApiDeTeste();
        await api.CriarBancoAsync();
        using var cliente = api.CriarCliente("Projetista");

        var respostas = await Task.WhenAll(
            cliente.PostAsJsonAsync("/api/desenhos", new CadastroDesenho("est-002", "Corte A")),
            cliente.PostAsJsonAsync("/api/desenhos", new CadastroDesenho("EST-002", "Corte B")));

        Assert.Single(respostas, resposta => resposta.StatusCode == HttpStatusCode.Created);
        Assert.Single(respostas, resposta => resposta.StatusCode == HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task ApiRecusaTituloVazioERetornaNaoEncontradoParaIdDesconhecido()
    {
        await using var api = new ApiDeTeste();
        await api.CriarBancoAsync();
        using var cliente = api.CriarCliente("Projetista");

        using var cadastro = await cliente.PostAsJsonAsync("/api/desenhos", new CadastroDesenho("EST-003", " "));
        using var consulta = await cliente.GetAsync($"/api/desenhos/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.BadRequest, cadastro.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, consulta.StatusCode);
    }
}
