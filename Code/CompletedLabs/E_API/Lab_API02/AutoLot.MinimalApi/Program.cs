// Copyright Information
// ==================================
// AutoLot - AutoLot.MinimalApi - Program.cs
// All samples copyright Philip Japikse
// http://www.skimedic.com 2026/11/27
// ==================================

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();



app.Run();

