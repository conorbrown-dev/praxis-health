using Microsoft.AspNetCore.Http.HttpResults;
using PraxisWellness.JournalEntry;
using PraxisWellness.JournalEntry.Abstractions;
using PraxisWellness.JournalEntry.Dtos;
using PraxisWellness.JournalEntry.Persistence;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// repos
builder.Services.AddScoped<IJournalEntryRepo, JournalEntryRepo>();

// services
builder.Services.AddScoped<IJournalEntryService, JournalEntryService>()

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}



app.MapPost("/journalEntries", () =>
    {
        journalEntryService.CreateAsync(requestDto);


        return;
    })
    .WithName("GetWeatherForecast");

await app.RunAsync();

