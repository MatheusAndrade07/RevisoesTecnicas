using Desenhos.Infrastructure;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Desenhos.IntegrationTests;

public sealed class ApiDeTeste : WebApplicationFactory<Program>
{
    private readonly string conexao = new SqlConnectionStringBuilder
    {
        DataSource = Environment.GetEnvironmentVariable("DESENHOS_TEST_SQL_SERVER") ?? @"(localdb)\MSSQLLocalDB",
        InitialCatalog = $"DesenhosTeste_{Guid.NewGuid():N}",
        IntegratedSecurity = true,
        TrustServerCertificate = true
    }.ConnectionString;

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("ConnectionStrings:Desenhos", conexao);
    }

    public async Task CriarBancoAsync()
    {
        await using var escopo = Services.CreateAsyncScope();
        var contexto = escopo.ServiceProvider.GetRequiredService<DesenhosDbContext>();
        await contexto.Database.MigrateAsync();
    }

    public override async ValueTask DisposeAsync()
    {
        var opcoes = new DbContextOptionsBuilder<DesenhosDbContext>().UseSqlServer(conexao).Options;
        await using var contexto = new DesenhosDbContext(opcoes);
        try
        {
            await contexto.Database.EnsureDeletedAsync();
        }
        finally
        {
            await base.DisposeAsync();
        }
    }
}
