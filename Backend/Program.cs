using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Hosting;
using Kamsoft3.Services;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.UseUrls("https://localhost:7777", "http://localhost:5000");

// --------------------------------------------------
// SERVICES
// --------------------------------------------------
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    }); // Add services for controllers
builder.Services.AddTransient<IContentParser, CsvContentParser>();
builder.Services.AddTransient<IContentParser, JsonContentParser>();
builder.Services.AddSingleton<ParserFactory>();

// --------------------------------------------------

var app = builder.Build();

app.UseHttpsRedirection();
app.MapControllers();

//app.MapGet("/tekst", () => Results.Text("Witaj świecie", "text/plain"));

app.Run();


