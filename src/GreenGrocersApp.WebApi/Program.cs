using GreenGrocersApp.WebApi.Data;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddDbContext<GroceryDbContext>(o =>
    o.UseSqlServer(builder.Configuration.GetConnectionString("GroceryDb")));

var app = builder.Build();

// Configure the HTTP request pipeline. Using scalar for local dev testing endpoints 
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();