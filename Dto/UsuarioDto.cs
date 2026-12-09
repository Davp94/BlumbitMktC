using System.ComponentModel.DataAnnotations;

namespace BlumbitMktC.Dto;

public record UsuarioDto(int Id, string Name, string Email, int[] RolIds);

public record CreateUsuarioDto(
    [Required]
    [EmailAddress(ErrorMessage = "El email no tiene formato válido")]
    [StringLength(150)]
    string Email,

    [Required]
    [StringLength(16, MinimumLength = 8)]
    [RegularExpression(@"^(?=.*[A-Z])(?=.*[a-z])(?=.*\d).+$", ErrorMessage = "Password must contain at least one uppercase letter, one lowercase letter, and one number.")]
    string Password,
    int[] RolIds);

public record UpdateUsuarioDto(string Name, string Email, string Password, int[] RolIds);