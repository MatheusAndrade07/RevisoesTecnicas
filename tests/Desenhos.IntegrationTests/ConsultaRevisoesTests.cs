using System.Net;
using System.Net.Http.Json;
using Desenhos.Api;
using Xunit;

namespace Desenhos.IntegrationTests;

public sealed class ConsultaRevisoesTests
{
    [Fact]
    public async Task HistoricoDistingueDesenhoSemRevisoesDeDesenhoInexistente()
    {
        await using var api = new ApiDeTeste();
        await api.CriarBancoAsync();
        using var cliente = api.CriarCliente("Projetista");
        var historico = await CadastrarDesenhoAsync(cliente, "EST-001");

        Assert.Empty((await cliente.GetFromJsonAsync<RevisaoResposta[]>(historico))!);
        using var vigente = await cliente.GetAsync($"{historico}/vigente");
        using var inexistente = await cliente.GetAsync($"/api/desenhos/{Guid.NewGuid()}/revisoes");
        Assert.Equal(HttpStatusCode.NotFound, vigente.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, inexistente.StatusCode);
    }

    [Fact]
    public async Task SomenteNovaAprovacaoSubstituiVigenteEHistoricoPreservaTodasAsRevisoes()
    {
        await using var api = new ApiDeTeste();
        await api.CriarBancoAsync();
        using var cliente = api.CriarCliente("Projetista");
        var historico = await CadastrarDesenhoAsync(cliente, "EST-001");
        using var revisor = api.CriarCliente("Revisor");
        var vigente = $"{historico}/vigente";
        var primeira = await EnviarAsync(cliente, historico, "A");
        (await revisor.PostAsync($"{primeira}/aprovacao", null)).EnsureSuccessStatusCode();

        var segunda = await EnviarAsync(cliente, historico, "B");
        Assert.Equal("A", (await cliente.GetFromJsonAsync<RevisaoResposta>(vigente))!.Codigo);
        (await revisor.PostAsJsonAsync($"{segunda}/rejeicao", new RejeicaoRevisao("Ajustar escala."))).EnsureSuccessStatusCode();
        Assert.Equal("A", (await cliente.GetFromJsonAsync<RevisaoResposta>(vigente))!.Codigo);

        var terceira = await EnviarAsync(cliente, historico, "C");
        (await revisor.PostAsync($"{terceira}/aprovacao", null)).EnsureSuccessStatusCode();
        Assert.Equal("C", (await cliente.GetFromJsonAsync<RevisaoResposta>(vigente))!.Codigo);

        var outroHistorico = await CadastrarDesenhoAsync(cliente, "EST-002");
        var outraRevisao = await EnviarAsync(cliente, outroHistorico, "D");
        (await revisor.PostAsync($"{outraRevisao}/aprovacao", null)).EnsureSuccessStatusCode();
        Assert.Equal("C", (await cliente.GetFromJsonAsync<RevisaoResposta>(vigente))!.Codigo);
        var revisoes = await cliente.GetFromJsonAsync<RevisaoResposta[]>(historico);
        Assert.NotNull(revisoes);
        Assert.Equal(new[] { "C", "B", "A" }, revisoes.Select(revisao => revisao.Codigo));
        Assert.Equal("Rejeitada", revisoes[1].Situacao);
        Assert.Equal("Ajustar escala.", revisoes[1].MotivoRejeicao);
    }

    private static async Task<string> CadastrarDesenhoAsync(HttpClient cliente, string codigo)
    {
        using var resposta = await cliente.PostAsJsonAsync("/api/desenhos", new CadastroDesenho(codigo, "Planta"));
        resposta.EnsureSuccessStatusCode();
        return $"{resposta.Headers.Location}/revisoes";
    }

    private static async Task<Uri> EnviarAsync(HttpClient cliente, string historico, string codigo)
    {
        using var resposta = await cliente.PostAsJsonAsync(historico, new EnvioRevisao(codigo));
        resposta.EnsureSuccessStatusCode();
        Assert.NotNull(resposta.Headers.Location);
        return resposta.Headers.Location;
    }
}
