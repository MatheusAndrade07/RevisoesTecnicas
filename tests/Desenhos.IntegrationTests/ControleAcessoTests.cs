using System.Net;
using Xunit;

namespace Desenhos.IntegrationTests;

public sealed class ControleAcessoTests
{
    [Theory]
    [InlineData(null, "GET", "/api/desenhos/{id}", HttpStatusCode.Unauthorized)]
    [InlineData(null, "POST", "/api/desenhos", HttpStatusCode.Unauthorized)]
    [InlineData("Visitante", "GET", "/api/desenhos/{id}/revisoes", HttpStatusCode.Forbidden)]
    [InlineData("Revisor", "POST", "/api/desenhos", HttpStatusCode.Forbidden)]
    [InlineData("Revisor", "POST", "/api/desenhos/{id}/revisoes", HttpStatusCode.Forbidden)]
    [InlineData("Projetista", "POST", "/api/desenhos/{id}/revisoes/{id}/aprovacao", HttpStatusCode.Forbidden)]
    [InlineData("Projetista", "POST", "/api/desenhos/{id}/revisoes/{id}/rejeicao", HttpStatusCode.Forbidden)]
    public async Task RecusaAcessoSemCredencialOuSemPerfilNecessario(
        string? perfil, string metodo, string rota, HttpStatusCode esperado)
    {
        await using var api = new ApiDeTeste();
        using var cliente = perfil is null ? api.CreateClient() : api.CriarCliente(perfil);
        using var pedido = new HttpRequestMessage(new HttpMethod(metodo), rota.Replace("{id}", Guid.NewGuid().ToString()));
        using var resposta = await cliente.SendAsync(pedido);
        Assert.Equal(esperado, resposta.StatusCode);
    }
}
