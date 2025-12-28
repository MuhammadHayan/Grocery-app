using MongoDB.Driver;
using Scalar.AspNetCore;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

// ---------------------------------------------------------
// 1. REGISTER CONFIGURATION & MONGODB CLIENT
// ---------------------------------------------------------

// Bind MongoDbSettings from appsettings.json
builder.Services.Configure<MongoDbSettings>(
    builder.Configuration.GetSection("MongoDbSettings"));

// Register IMongoClient as a Singleton (Critical for performance/pooling)
builder.Services.AddSingleton<IMongoClient>(sp => 
{
    var settings = sp.GetRequiredService<IOptions<MongoDbSettings>>().Value;
    return new MongoClient(settings.ConnectionString);
});

// ---------------------------------------------------------
// 2. REGISTER APPLICATION SERVICES (SCOPED)
// ---------------------------------------------------------
builder.Services.AddScoped<UsersService>();
builder.Services.AddScoped<ItemsService>();

// ---------------------------------------------------------
// 3. API & OPENAPI SETUP (SCALAR)
// ---------------------------------------------------------
builder.Services.AddControllers();

// .NET 9+ approach for OpenAPI document generation
builder.Services.AddOpenApi(); 

var app = builder.Build();

// ---------------------------------------------------------
// 4. CONFIGURE HTTP PIPELINE & SCALAR UI
// ---------------------------------------------------------
if (app.Environment.IsDevelopment())
{
    // Generates the openapi.json file required by Scalar
    app.MapOpenApi(); 

    // Configure Scalar API Reference
    app.MapScalarApiReference(options => 
    {
        options.WithTitle("Coffee App API")
               .WithTheme(ScalarTheme.Moon)
               .WithDefaultHttpClient(ScalarTarget.CSharp, ScalarClient.HttpClient);
    });

    // Optional: Redirect root URL to Scalar for easier testing
    app.MapGet("/", () => Results.Redirect("/scalar/v1"));
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();
