using PixlparcTestTask.Api.Validation;
using System.ComponentModel.DataAnnotations;

namespace PixlparcTestTask.Api.Contracts;

public record RequestCodeRequest(
    [Required]
    [StrictEmail]
    string Email);