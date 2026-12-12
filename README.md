# Revisões Técnicas

API REST em ASP.NET Core para o acompanhamento de desenhos técnicos. Permite cadastrar desenhos, enviar revisões para análise e consultá-las por identificador.

## Executar no Windows

Instale o SDK .NET 10 e o SQL Server Express LocalDB. Na raiz da solução, execute:

```powershell
$env:ASPNETCORE_ENVIRONMENT = "Development"
dotnet tool restore
dotnet ef database update --project src/Desenhos.Infrastructure --startup-project src/Desenhos.Api
dotnet run --project src/Desenhos.Api --urls http://localhost:5090
```

Abra [Swagger UI](http://localhost:5090/swagger). Para usar outra instância do SQL Server, configure a variável de ambiente `ConnectionStrings__Desenhos` antes de aplicar a migração.

## Cadastrar e consultar um desenho

Envie um `POST /api/desenhos` com o código e o título:

```json
{
  "codigo": "EST-001",
  "titulo": "Planta de fundações"
}
```

A resposta `201 Created` inclui o identificador e o endereço de consulta no cabeçalho `Location`. Use esse endereço em um `GET` para recuperar o desenho. O código é único e normalizado em maiúsculas. Repeti-lo retorna `409 Conflict`.

## Enviar uma revisão

Envie um `POST /api/desenhos/{desenhoId}/revisoes` com `{ "codigo": "A" }`. O envio registra o código da revisão, o desenho, a data em UTC e a situação `EmAnalise`. Consulte a revisão pelo endereço retornado em `Location`.

O código pode ter até 20 caracteres e é único dentro de cada desenho. Dois desenhos podem ter uma revisão A. Repetir o código no mesmo desenho retorna `409 Conflict`, e enviar uma revisão para um desenho inexistente retorna `404 Not Found`.

## Aprovar ou rejeitar uma revisão

A partir do endereço de consulta da revisão, envie um `POST` para `/aprovacao` sem corpo ou para `/rejeicao` com `{ "motivo": "Falta indicar a escala da planta." }`. O motivo é obrigatório na rejeição e aceita até 500 caracteres.

A decisão retorna `204 No Content`. Ao consultar a revisão, os campos `situacao`, `decididaEm` e `motivoRejeicao` mostram o resultado. Só é possível decidir uma revisão em análise. Uma segunda decisão retorna `409 Conflict`.

## Consultar a revisão vigente e o histórico

Use `GET /api/desenhos/{desenhoId}/revisoes/vigente` para obter a revisão com aprovação mais recente. O envio ou a rejeição de outra revisão preserva a vigente. Sem aprovação, a consulta retorna `404`.

Use `GET /api/desenhos/{desenhoId}/revisoes` para listar todas as revisões do desenho, da enviada mais recentemente à mais antiga. Um desenho sem revisões retorna uma lista vazia. Um desenho inexistente retorna `404`.

## Testes

```powershell
dotnet test RevisoesTecnicas.slnx -c Release
```

Os testes unitários cobrem as regras de código e título. Os testes de integração exercitam as rotas HTTP com bancos temporários criados no LocalDB e removidos ao final. Para executá-los em outra instância com autenticação integrada, defina `DESENHOS_TEST_SQL_SERVER` com o nome do servidor. A conta precisa poder criar e excluir os bancos de teste.
