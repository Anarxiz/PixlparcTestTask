using StackExchange.Redis;
using Microsoft.AspNetCore.HttpOverrides;
using PixlparcTestTask.Api.Extensions;
using PixlparcTestTask.Api.Services;
using PixlparcTestTask.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddApiRateLimiting();
builder.Services.Configure<RabbitMqOptions>(
    builder.Configuration.GetRequiredSection(RabbitMqOptions.SectionName));
builder.Services.AddSingleton<MailQueuePublisher>();
builder.Services.AddScoped<RegistrationService>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("React", policy =>
    {
        policy
            .WithOrigins("http://localhost:5173", "http://127.0.0.1:5173")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

builder.Services.AddSingleton<IConnectionMultiplexer>(_ =>
{
    var connectionString = builder.Configuration.GetConnectionString("Redis")
        ?? "localhost:6379";

    return ConnectionMultiplexer.Connect(connectionString);
});

var app = builder.Build();

app.UseForwardedHeaders(new ForwardedHeadersOptions
{
    ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
});

app.UseHttpsRedirection();
app.UseRouting();
app.UseCors("React");
app.UseRateLimiter();
app.UseAuthorization();
app.MapControllers();

app.Run();
