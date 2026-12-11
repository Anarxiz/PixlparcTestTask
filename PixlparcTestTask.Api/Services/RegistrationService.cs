using System.Security.Cryptography;
using PixlparcTestTask.Infrastructure;
using StackExchange.Redis;

namespace PixlparcTestTask.Api.Services;

public class RegistrationService
{
    private readonly MailQueuePublisher _publisher;
    private readonly IDatabase _redisDb;

    public RegistrationService(MailQueuePublisher publisher, IConnectionMultiplexer redis)
    {
        _publisher = publisher;
        _redisDb = redis.GetDatabase();
    }

    public async Task RequestCodeAsync(string email, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();

        var code = RandomNumberGenerator.GetInt32(100_000, 1_000_000).ToString();

        await _redisDb.StringSetAsync(
            GetCacheKey(email),
            code,
            expiry: TimeSpan.FromMinutes(5));

        await _publisher.PublishAsync(new SendRegistrationEmail(email, code), ct);
    }

    public async Task<bool> VerifyCodeAsync(string email, string code, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();

        var key = GetCacheKey(email);
        var transaction = _redisDb.CreateTransaction();

        // Удаляем запись, только если в Redis всё ещё находится введённый код.
        transaction.AddCondition(Condition.StringEqual(key, code));

        // Команда ставится в очередь транзакции: await возможен после ExecuteAsync.
        var deleteTask = transaction.KeyDeleteAsync(key);
        var committed = await transaction.ExecuteAsync();

        return committed && await deleteTask;
    }

    private static string GetCacheKey(string email)
        => $"registration:code:{email.Trim().ToLowerInvariant()}";
}
