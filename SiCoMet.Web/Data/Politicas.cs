using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components.Authorization;

namespace SiCoMet.Web.Data;

/// <summary>
/// Políticas de autorización: qué roles pueden hacer cada cosa. Es la única fuente
/// de la matriz de accesos; para cambiar un permiso basta con tocar Registrar().
/// </summary>
public static class Politicas
{
    /// <summary>Ver Calibraciones, Plan, Instrumentos y Tanques (listados y fichas).</summary>
    public const string VerModulos = nameof(VerModulos);

    /// <summary>Ver catálogos: Áreas, Tipos de instrumento y Productos.</summary>
    public const string VerCatalogos = nameof(VerCatalogos);

    /// <summary>Enviar instrumentos al taller.</summary>
    public const string EnviarCalibracion = nameof(EnviarCalibracion);

    /// <summary>Registrar resultados de calibración y aforos de tanques (con su certificado).</summary>
    public const string RegistrarResultados = nameof(RegistrarResultados);

    /// <summary>Corregir registros ya guardados: adjuntar o reemplazar certificados.</summary>
    public const string CorregirRegistros = nameof(CorregirRegistros);

    /// <summary>Crear y editar instrumentos, tanques y catálogos.</summary>
    public const string GestionarMaestros = nameof(GestionarMaestros);

    /// <summary>Eliminar instrumentos, tanques y catálogos.</summary>
    public const string Eliminar = nameof(Eliminar);

    /// <summary>Consultar Auditoría y Control de acceso.</summary>
    public const string VerAuditoria = nameof(VerAuditoria);

    /// <summary>Gestionar usuarios y sus roles.</summary>
    public const string GestionarUsuarios = nameof(GestionarUsuarios);

    public static void Registrar(AuthorizationOptions o)
    {
        o.AddPolicy(VerModulos, p => p.RequireRole(Roles.Calibrador, Roles.Directores, Roles.Tecnicos, Roles.Usuario));
        o.AddPolicy(VerCatalogos, p => p.RequireRole(Roles.Calibrador, Roles.Directores, Roles.Tecnicos));
        o.AddPolicy(EnviarCalibracion, p => p.RequireRole(Roles.Calibrador, Roles.Directores, Roles.Tecnicos));
        o.AddPolicy(RegistrarResultados, p => p.RequireRole(Roles.Calibrador));
        o.AddPolicy(CorregirRegistros, p => p.RequireRole(Roles.Calibrador, Roles.Directores));
        o.AddPolicy(GestionarMaestros, p => p.RequireRole(Roles.Calibrador, Roles.Directores));
        o.AddPolicy(Eliminar, p => p.RequireRole(Roles.Calibrador));
        o.AddPolicy(VerAuditoria, p => p.RequireRole(Roles.Calibrador, Roles.Directores));
        o.AddPolicy(GestionarUsuarios, p => p.RequireRole(Roles.Calibrador));
    }
}

/// <summary>
/// Consulta si el usuario actual cumple una política. Se usa para mostrar u ocultar
/// botones y, sobre todo, para volver a comprobar el permiso en el servidor justo antes
/// de guardar (ocultar el botón no basta).
/// </summary>
public class PermisosService(AuthenticationStateProvider estado, IAuthorizationService autorizacion)
{
    public async Task<bool> TieneAsync(string politica)
    {
        var usuario = (await estado.GetAuthenticationStateAsync()).User;
        return (await autorizacion.AuthorizeAsync(usuario, politica)).Succeeded;
    }
}
