using ServiceOrderManager.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Controllers (estilo parecido com o do Spring MVC: classes terminando em Controller)
builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Banco, repositórios e demais serviços de infraestrutura
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

// Swagger só no ambiente de desenvolvimento
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
