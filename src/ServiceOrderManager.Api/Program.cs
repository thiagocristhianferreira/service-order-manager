using ServiceOrderManager.Api;
using ServiceOrderManager.Api.Common;
using ServiceOrderManager.Application;
using ServiceOrderManager.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// cada camada expõe seu próprio "Add..." pra manter o Program enxuto
builder.Services.AddPresentation(builder.Configuration);
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

// aplica as migrations no startup (pode ser desligado no appsettings)
if (builder.Configuration.GetValue("RunMigrationsOnStartup", true))
    await app.ApplyMigrationsAsync();

// converte exceções em respostas HTTP padronizadas
app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

// expõe a classe Program para os testes de integração (WebApplicationFactory)
public partial class Program;
