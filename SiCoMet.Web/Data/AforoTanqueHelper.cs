namespace SiCoMet.Web.Data;

/// <summary>Estado del certificado de aforo de un tanque. Derivado, no se guarda.</summary>
public enum EstadoAforo
{
    Vigente,
    PorVencer,
    Vencido,
    /// <summary>Sin aforos registrados, o el último no tiene fecha de vigencia.</summary>
    SinCertificado
}

public static class AforoTanqueHelper
{
    /// <summary>Aforo más reciente: el de mayor fecha de aforo (desempata por Id).</summary>
    public static AforoTanque? Ultimo(IEnumerable<AforoTanque> aforos) =>
        aforos
            .OrderByDescending(a => a.FechaAforo)
            .ThenByDescending(a => a.Id)
            .FirstOrDefault();

    /// <summary>Usa el mismo período de aviso que las calibraciones de instrumentos.</summary>
    public static EstadoAforo Calcular(AforoTanque? ultimo, DateOnly hoy)
    {
        if (ultimo?.VigenciaHasta is null)
            return EstadoAforo.SinCertificado;
        if (ultimo.VigenciaHasta.Value < hoy)
            return EstadoAforo.Vencido;
        if (ultimo.VigenciaHasta.Value <= hoy.AddDays(CalibracionEstadoHelper.DiasAvisoVencimiento))
            return EstadoAforo.PorVencer;
        return EstadoAforo.Vigente;
    }

    public static string Etiqueta(EstadoAforo estado) => estado switch
    {
        EstadoAforo.Vigente => "Vigente",
        EstadoAforo.PorVencer => "Por vencer",
        EstadoAforo.Vencido => "Vencido",
        _ => "Sin certificado"
    };

    /// <summary>Sufijo de las clases CSS de estado (badge-*, card-*).</summary>
    public static string Clase(EstadoAforo estado) => estado switch
    {
        EstadoAforo.Vigente => "vigente",
        EstadoAforo.PorVencer => "porvencer",
        EstadoAforo.Vencido => "vencida",
        _ => "neutro"
    };
}
