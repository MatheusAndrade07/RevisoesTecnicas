using System.IdentityModel.Tokens.Jwt;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.TestHost;
using Microsoft.IdentityModel.Tokens;
using Desenhos.Infrastructure;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Desenhos.IntegrationTests;

public sealed class ApiDeTeste : WebApplicationFactory<Program>
{
    private const string Emissor = "testes-revisoes";
    private const string Audiencia = "api-revisoes";
    private readonly SymmetricSecurityKey chave = new(RandomNumberGenerator.GetBytes(32));

    private readonly string conexao = new SqlConnectionStringBuilder
    {
        DataSource = Environment.GetEnvironmentVariable("DESENHOS_TEST_SQL_SERVER") ?? @"(localdb)\MSSQLLocalDB",
        InitialCatalog = $"DesenhosTeste_{Guid.NewGuid():N}",
        IntegratedSecurity = true,
        TrustServerCertificate = true
    }.ConnectionString;

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.ConfigureTestServices(servicos =>
            servicos.PostConfigure<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme, opcoes =>
            {
                opcoes.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidIssuer = Emissor,
                    ValidAudience = Audiencia,
                    IssuerSigningKey = chave,
                    ValidateIssuerSigningKey = true
                };
            }));
        builder.UseSetting("ConnectionStrings:Desenhos", conexao);
    }

    public HttpClient CriarCliente(string perfil)
    {
        var token = new JwtSecurityToken(Emissor, Audiencia, [new Claim("role", perfil)],
            expires: DateTime.UtcNow.AddMinutes(10),
            signingCredentials: new SigningCredentials(chave, SecurityAlgorithms.HmacSha256));
        var cliente = CreateClient();
        cliente.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer",
            new JwtSecurityTokenHandler().WriteToken(token));
        return cliente;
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
