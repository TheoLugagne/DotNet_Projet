// Serveur d'entraînement Labyrinth Runners (API minimale ASP.Net).

var builder = WebApplication.CreateBuilder(args);

// Erreurs au format ProblemDetails, comme le demande l'API.
builder.Services.AddProblemDetails();

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

app.MapGet("/health", () => Results.Ok(new { Status = "ok" }))
   .WithName("Health");

app.Run();

/// <summary>Rendu accessible aux tests d'intégration (WebApplicationFactory).</summary>
public partial class Program;
