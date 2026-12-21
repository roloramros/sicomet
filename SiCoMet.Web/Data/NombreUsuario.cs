using System.Text.RegularExpressions;

namespace SiCoMet.Web.Data;

/// <summary>
/// Reglas del nombre de usuario con el que se inicia sesión. Se guarda siempre en
/// minúsculas; el inicio de sesión no distingue mayúsculas de minúsculas.
/// </summary>
public static class NombreUsuario
{
    public const string Patron = @"^[A-Za-z0-9._-]{3,30}$";

    public const string Mensaje =
        "El usuario debe tener de 3 a 30 caracteres: letras sin acentos, números, punto, guion o guion bajo (sin espacios).";

    public static string Normalizar(string valor) => valor.Trim().ToLowerInvariant();

    public static bool EsValido(string valor) => Regex.IsMatch(valor, Patron);
}
