using System;
using System.ComponentModel.DataAnnotations;

namespace BlumbitMktC.Dto;

public record LoginRequestDto(
    [Required]
    [EmailAddress(ErrorMessage = "el email no tiene formato válido")]
    string Email,

    [Required]
    string Password);

public record AuthUserDto(
    string Email, 
    IReadOnlyList<string> Roles,
    IReadOnlyList<string> permisos);

public record AuthResponseDto(
    string Token,
    string ExpiresAt,
    AuthUserDto User);