using Desenhos.Api.Seguranca;
using Desenhos.Application;
using Desenhos.Infrastructure;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AdicionarControleAcesso();
builder.Services.AddDbContext<DesenhosDbContext>(opcoes =>
    opcoes.UseSqlServer(builder.Configuration.GetConnectionString("Desenhos")));
builder.Services.AddScoped<IRepositorioDesenhos, RepositorioDesenhos>();
builder.Services.AddScoped<CadastrarDesenho>();
builder.Services.AddScoped<IRepositorioRevisoes, RepositorioRevisoes>();
builder.Services.AddSingleton(TimeProvider.System);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();

public partial class Program { }
