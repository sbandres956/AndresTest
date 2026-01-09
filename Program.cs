using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.EntityFrameworkCore;
using ScoreClientApi.Application.Abstraction;
using ScoreClientApi.Infraestructure;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddLogging();

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddMediatR(cfg =>
{
    //Registramo el emsamblado de servicios
    cfg.RegisterServicesFromAssemblyContaining<Program>();
    //Tiempo de vida 
    cfg.Lifetime = ServiceLifetime.Scoped;
});


builder.Services.AddDbContext<ApplicationDbContext>(options =>
options.UseInMemoryDatabase("Client")
);

//builder.Services.AddScoped<IService, Service>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
