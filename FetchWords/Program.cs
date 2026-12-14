using FetchWords.Interfaces;
using FetchWords.Providers;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

// Sessions live in memory for the lifetime of the app, so the provider is a singleton.
var sessionTimeoutSeconds = builder.Configuration.GetValue<int>("sessionTimeout");
builder.Services.AddSingleton<ISessionProvider>(new SessionProvider(sessionTimeoutSeconds));

var app = builder.Build();

// API docs: OpenAPI document at /openapi/v1.json, Swagger UI at /swagger.
app.MapOpenApi();
app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "FetchWords v1"));

// The game itself: wwwroot/index.html at "/", plus wwwroot/frontend/**.
app.UseDefaultFiles();
app.UseStaticFiles();

app.MapControllers();

app.Run();
