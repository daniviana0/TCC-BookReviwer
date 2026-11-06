using System.ComponentModel.DataAnnotations;

namespace BookReviewer.API.DTOs;

public class RegisterRequestDto
{
    [Required(ErrorMessage = "Informe seu nome.")]
    [StringLength(60, MinimumLength = 2, ErrorMessage = "O nome deve ter entre 2 e 60 caracteres.")]
    public string Nome { get; set; }

    [Required(ErrorMessage = "Informe seu e-mail.")]
    [EmailAddress(ErrorMessage = "Informe um e-mail válido.")]
    [StringLength(256)]
    public string Email { get; set; }

    [Required(ErrorMessage = "Informe uma senha.")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "A senha deve ter pelo menos 6 caracteres.")]
    public string Senha { get; set; }
}

public class LoginRequestDto
{
    [Required(ErrorMessage = "Informe seu e-mail.")]
    [EmailAddress(ErrorMessage = "Informe um e-mail válido.")]
    public string Email { get; set; }

    [Required(ErrorMessage = "Informe sua senha.")]
    public string Senha { get; set; }
}

public class AuthResponseDto
{
    public string Token { get; set; }
    public DateTime Expiration { get; set; }
    public UserDto User { get; set; }
}

/// <summary>Dados básicos do usuário. Perfil = roles separadas por vírgula.</summary>
public class UserDto
{
    public string Id { get; set; }
    public string Nome { get; set; }
    public string Email { get; set; }
    public string Perfil { get; set; }
    public bool Ativo { get; set; }
}

public class TokenValidationResponseDto
{
    public bool Valido { get; set; }
    public UserDto User { get; set; }
}
