using SmhiWeather.Client;
using SmhiWeather.Core;
using SmhiWeather.Core.Services;

var builder = WebApplication.CreateBuilder(args);

// --- Configuration -------------------------------------------------------
var smhiOptions = builder.Configuration.GetSection("Smhi").Get<SmhiOptions>() ?? new SmhiOptions();
builder.Services.AddSingleton(smhiOptions);

// --- SMHI boundary client (typed HttpClient) -----------------------------
builder.Services.AddHttpClient<ISmhiClient, SmhiClient>(http =>
{
    // Trailing slash so relative request paths resolve under the "/api" root.
    http.BaseAddress = new Uri(smhiOptions.BaseUrl.TrimEnd('/') + "/");
    http.Timeout = smhiOptions.Timeout;
});

// --- Domain services -----------------------------------------------------
builder.Services.AddScoped<StationResolver>();
builder.Services.AddScoped<TemperatureService>();
builder.Services.AddScoped<RainfallService>();

// --- Swagger / OpenAPI ---------------------------------------------------
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Interactive API docs at /swagger.
app.UseSwagger();
app.UseSwaggerUI();

// Translate domain/boundary failures into meaningful HTTP responses.
app.Use(async (context, next) =>
{
    try
    {
        await next();
    }
    catch (CityNotFoundException ex)
    {
        await Results.NotFound(new { error = ex.Message, city = ex.City })
            .ExecuteAsync(context);
    }
    catch (SmhiException ex)
    {
        await Results.Json(new { error = ex.Message }, statusCode: StatusCodes.Status502BadGateway)
            .ExecuteAsync(context);
    }
});

app.MapGet("/api/temperature/average", (TemperatureService service, CancellationToken ct) =>
    service.GetSwedenAverageLastHourAsync(ct));

app.MapGet("/api/temperature", (TemperatureService service, string? city, CancellationToken ct) =>
    service.GetCityTemperatureLastHourAsync(string.IsNullOrWhiteSpace(city) ? "Lund" : city, ct));

app.MapGet("/api/rainfall", (RainfallService service, string? city, CancellationToken ct) =>
    service.GetCityTotalLastMonthsAsync(string.IsNullOrWhiteSpace(city) ? "Lund" : city, ct));

app.Run();
