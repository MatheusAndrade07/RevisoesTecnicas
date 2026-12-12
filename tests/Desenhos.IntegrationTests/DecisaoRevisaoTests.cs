using System.Net;
using System.Net.Http.Json;
using Desenhos.Api;
using Xunit;

namespace Desenhos.IntegrationTests;

public sealed class DecisaoRevisaoTests
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task DecisaoFicaDisponivelNaConsultaEImpedeNovaDecisao(bool aprovar)
    {
        await using var api = new ApiDeTeste();
        await api.CriarBancoAsync();
        using var projetista = api.CriarCliente("Projetista");
        using var cliente = api.CriarCliente("Revisor");
        var endereco = await EnviarRevisaoAsync(projetista);
        const string motivo = "Falta indicar a escala.";

        using var decisao = aprovar
            ? await cliente.PostAsync($"{endereco}/aprovacao", null)
            : await cliente.PostAsJsonAsync($"{endereco}/rejeicao", new RejeicaoRevisao(motivo));
        Assert.Equal(HttpStatusCode.NoContent, decisao.StatusCode);

        using var repeticao = await cliente.PostAsync($"{endereco}/aprovacao", null);
        Assert.Equal(HttpStatusCode.Conflict, repeticao.StatusCode);
        var revisao = await cliente.GetFromJsonAsync<RevisaoResposta>(endereco);
        Assert.NotNull(revisao);
        Assert.Equal(aprovar ? "Aprovada" : "Rejeitada", revisao.Situacao);
        Assert.Equal(aprovar ? null : motivo, revisao.MotivoRejeicao);
        Assert.NotNull(revisao.DecididaEm);
    }

    [Fact]
    public async Task DecisoesSimultaneasPreservamSomenteADecisaoAceita()
    {
        await using var api = new ApiDeTeste();
        await api.CriarBancoAsync();
        using var projetista = api.CriarCliente("Projetista");
        using var cliente = api.CriarCliente("Revisor");
        var endereco = await EnviarRevisaoAsync(projetista);

        var respostas = await Task.WhenAll(
            cliente.PostAsync($"{endereco}/aprovacao", null),
            cliente.PostAsJsonAsync($"{endereco}/rejeicao", new RejeicaoRevisao("Corrigir cotas.")));

        Assert.Single(respostas, resposta => resposta.StatusCode == HttpStatusCode.NoContent);
        Assert.Single(respostas, resposta => resposta.StatusCode == HttpStatusCode.Conflict);
        var revisao = await cliente.GetFromJsonAsync<RevisaoResposta>(endereco);
        Assert.NotNull(revisao);
        Assert.Equal(respostas[0].IsSuccessStatusCode ? "Aprovada" : "Rejeitada", revisao.Situacao);
    }

    [Fact]
    public async Task MotivoEmBrancoOuDesenhoIncorretoPreservamRevisaoEmAnalise()
    {
        await using var api = new ApiDeTeste();
        await api.CriarBancoAsync();
        using var projetista = api.CriarCliente("Projetista");
        using var cliente = api.CriarCliente("Revisor");
        var endereco = await EnviarRevisaoAsync(projetista);
        var revisao = await cliente.GetFromJsonAsync<RevisaoResposta>(endereco);
        Assert.NotNull(revisao);

        using var invalida = await cliente.PostAsJsonAsync($"{endereco}/rejeicao", new RejeicaoRevisao(" "));
        using var outroDesenho = await cliente.PostAsync($"/api/desenhos/{Guid.NewGuid()}/revisoes/{revisao.Id}/aprovacao", null);

        Assert.Equal(HttpStatusCode.BadRequest, invalida.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, outroDesenho.StatusCode);
        Assert.Equal(revisao, await cliente.GetFromJsonAsync<RevisaoResposta>(endereco));
    }

    private static async Task<Uri> EnviarRevisaoAsync(HttpClient cliente)
    {
        using var desenho = await cliente.PostAsJsonAsync("/api/desenhos", new CadastroDesenho("EST-001", "Planta"));
        desenho.EnsureSuccessStatusCode();
        using var envio = await cliente.PostAsJsonAsync($"{desenho.Headers.Location}/revisoes", new EnvioRevisao("A"));
        envio.EnsureSuccessStatusCode();
        Assert.NotNull(envio.Headers.Location);
        return envio.Headers.Location;
    }
}
