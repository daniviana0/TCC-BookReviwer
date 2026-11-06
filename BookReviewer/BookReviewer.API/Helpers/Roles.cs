namespace BookReviewer.API.Helpers;

public static class Roles
{
    public const string Admin = "Administrador";
    public const string Cliente = "Cliente";

    public static readonly string[] All = [Admin, Cliente];
}
