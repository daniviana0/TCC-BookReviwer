namespace BookReviewer.API.Helpers;

/// <summary>Traduz os códigos de erro do ASP.NET Identity para mensagens em português.</summary>
public static class TranslateIdentityErrors
{
    public static string TranslateErrorMessage(string codeError) => codeError switch
    {
        "DuplicateUserName" or "DuplicateEmail" => "Este e-mail já está sendo utilizado.",
        "InvalidEmail" => "E-mail inválido.",
        "InvalidUserName" => "Login inválido.",
        "PasswordTooShort" => "Senha muito curta.",
        "PasswordRequiresNonAlphanumeric" => "A senha deve conter ao menos um caractere especial.",
        "PasswordRequiresDigit" => "A senha deve conter ao menos um dígito (0-9).",
        "PasswordRequiresLower" => "A senha deve conter ao menos uma letra minúscula.",
        "PasswordRequiresUpper" => "A senha deve conter ao menos uma letra maiúscula.",
        "PasswordRequiresUniqueChars" => "A senha deve conter mais caracteres diferentes.",
        "PasswordMismatch" => "Senha incorreta.",
        "UserAlreadyInRole" => "O usuário já possui este perfil.",
        "UserNotInRole" => "O usuário não possui este perfil.",
        "InvalidToken" => "Token inválido.",
        "ConcurrencyFailure" => "O registro foi alterado por outra operação. Tente novamente.",
        _ => "Ocorreu um erro desconhecido."
    };
}
