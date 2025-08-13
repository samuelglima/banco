using Banco.Application.Services;
using Banco.Domain.Interfaces;
using Banco.Domain.Services;
using Banco.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Registrar dependências DDD
builder.Services.AddSingleton<TransferenciaService>();
builder.Services.AddSingleton<TransferenciaAppService>();
builder.Services.AddSingleton<IContaBancariaRepository, ContaBancariaRepository>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
