using System.ComponentModel.DataAnnotations;
using System.Net.Mail;

namespace PixlparcTestTask.Api.Validation;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter)]
public sealed class StrictEmailAttribute : ValidationAttribute
{
    public static bool IsValid(string? value)
    {
        if (string.IsNullOrWhiteSpace(value) || value.Length > 254)
            return false;

        if (!MailAddress.TryCreate(value, out var address) || address.Address != value)
            return false;

        var at = value.LastIndexOf('@');
        if (at < 1 || at > 64)
            return false;

        var domain = value[(at + 1)..];
        return domain.Contains('.')
            && !domain.StartsWith('.')
            && !domain.EndsWith('.')
            && !domain.Contains("..");
    }

    public override bool IsValid(object? value) => IsValid(value as string);
}