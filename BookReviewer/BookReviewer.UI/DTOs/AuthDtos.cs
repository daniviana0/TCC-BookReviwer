namespace BookReviewer.UI.DTOs;

// POST auth/login
public class LoginRequestDto
{
    public string Email { get; set; }
    public string Senha { get; set; }
}

// POST auth/register
public class RegisterRequestDto
{
    public string Nome { get; set; }
    public string Email { get; set; }
    public string Senha { get; set; }
}

// Resposta de auth/login e auth/register
public class AuthResponseDto
{
    public string Token { get; set; }
    public DateTime Expiration { get; set; }
    public UserDto User { get; set; }
}

public class UserDto
{
    public string Id { get; set; }
    public string Nome { get; set; }
    public string Email { get; set; }
    public string Perfil { get; set; }
    public bool Ativo { get; set; } = true;
}
