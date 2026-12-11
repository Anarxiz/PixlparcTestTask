using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;

namespace PixlparcTestTask.Api.Extensions;

public static class RateLimitingExtensions
{
    public const string EmailRequestPolicy = "EmailRequestPolicy";
    public const string CodeVerifyPolicy = "CodeVerifyPolicy";

    public static IServiceCollection AddApiRateLimiting(this IServiceCollection services)
    {
        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

            options.OnRejected = async (context, cancellationToken) =>
            {
                context.HttpContext.Response.ContentType = "application/json";
                await context.HttpContext.Response.WriteAsJsonAsync(
                    new { Message = "Слишком много запросов. Пожалуйста, попробуйте позже." },
                    cancellationToken);
            };

            options.AddPolicy(EmailRequestPolicy, httpContext =>
            {
                var ipAddress = httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";

                return RateLimitPartition.GetTokenBucketLimiter(
                    partitionKey: ipAddress,
                    factory: _ => new TokenBucketRateLimiterOptions
                    {
                        TokenLimit = 20,
                        ReplenishmentPeriod = TimeSpan.FromMinutes(1),
                        TokensPerPeriod = 5,
                        AutoReplenishment = true,
                        QueueLimit = 0
                    });
            });

            options.AddPolicy(CodeVerifyPolicy, httpContext =>
            {
                var ipAddress = httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";

                return RateLimitPartition.GetFixedWindowLimiter(
                    partitionKey: ipAddress,
                    factory: _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = 30,
                        Window = TimeSpan.FromMinutes(1),
                        QueueLimit = 0
                    });
            });
        });

        return services;
    }
}
