namespace BookReviewer.UI.Infrastructure;

public static class SessionKeys
{
    public const string Token = "BookReviewer.JwtToken";
}

public static class Roles
{
    public const string Admin = "Administrador";
    public const string User = "Cliente";
}

public static class Policies
{
    public const string Admin = "AdminOnly";
}

public static class TempDataKeys
{
    public const string Success = "Sucesso";
    public const string Error = "Erro";
    public const string ReviewError = "ReviewErro";
    public const string ReviewNota = "ReviewNota";
    public const string ReviewComentario = "ReviewComentario";
}
