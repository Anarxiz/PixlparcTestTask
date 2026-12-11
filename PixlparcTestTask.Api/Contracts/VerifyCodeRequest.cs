using PixlparcTestTask.Api.Validation;
using System.ComponentModel.DataAnnotations;

namespace PixlparcTestTask.Api.Contracts;

// Отдельный DTO для HTTP-запроса, чтобы не связывать публичный API с контрактом очереди (SendRegistrationEmail)
public record VerifyCodeRequest(
    [Required]
    [StrictEmail]
    string Email,

    [Required]
    [StringLength(6, MinimumLength = 6)] 
    string Code);
