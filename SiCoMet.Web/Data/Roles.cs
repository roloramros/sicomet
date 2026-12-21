namespace SiCoMet.Web.Data;

public static class Roles
{
    public const string Calibrador = "Calibrador";
    public const string Directores = "Directores";
    public const string Tecnicos = "Técnicos";
    public const string Usuario = "Usuario";

    public static readonly string[] Todos =
    {
        Calibrador,
        Directores,
        Tecnicos,
        Usuario
    };
}
