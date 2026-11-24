using Microsoft.EntityFrameworkCore;
using Wildink.Application.Interfaces;
using Wildink.Application.Services;
using Wildink.Infrastructure.Data;
using Wildink.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddSwaggerGen();

//registering dbcontext
builder.Services.AddDbContext<ApplicationDbContext>(
    provider => provider.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultString")));

//registering registration repository service 
builder.Services.AddScoped<IUserRepository, UserRepository>();

//registering registoration auth service
builder.Services.AddScoped<IAuthService, AuthService>();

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
