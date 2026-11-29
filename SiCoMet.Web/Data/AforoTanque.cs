using System.ComponentModel.DataAnnotations;

namespace SiCoMet.Web.Data;

/// <summary>
/// Un aforo (calibración) de un tanque, con su certificado. Cada aforo nuevo se agrega al
/// historial; el estado actual del tanque se deriva del más reciente (ver <see cref="AforoTanqueHelper"/>).
/// </summary>
public class AforoTanque
{
    public int Id { get; set; }

    public int TanqueId { get; set; }
    public Tanque Tanque { get; set; } = null!;

    /// <summary>Fecha en que se realizó el aforo.</summary>
    public DateOnly FechaAforo { get; set; }

    /// <summary>
    /// Fecha hasta la que es válido el certificado. Obligatoria al registrar un aforo nuevo;
    /// puede ser nula solo en datos traídos del esquema anterior.
    /// </summary>
    public DateOnly? VigenciaHasta { get; set; }

    /// <summary>Número del certificado de aforo. Obligatorio en aforos nuevos.</summary>
    [MaxLength(100)]
    public string? CertificadoNumero { get; set; }

    [MaxLength(200)]
    public string? EntidadAforo { get; set; }

    /// <summary>Nombre original del PDF del certificado, tal como lo subió el usuario.</summary>
    [MaxLength(255)]
    public string? CertificadoArchivoNombre { get; set; }

    /// <summary>Nombre interno del archivo en la carpeta de certificados (aleatorio, sin ruta).</summary>
    [MaxLength(100)]
    public string? CertificadoArchivoRuta { get; set; }

    /// <summary>Tamaño del PDF en bytes.</summary>
    public long? CertificadoArchivoTamano { get; set; }

    /// <summary>Fecha y hora (UTC) en que se adjuntó el PDF.</summary>
    public DateTime? CertificadoArchivoFecha { get; set; }

    [MaxLength(500)]
    public string? Observaciones { get; set; }

    public string? RegistradoPorId { get; set; }
    public ApplicationUser? RegistradoPor { get; set; }

    /// <summary>Fecha y hora (UTC) en que se registró en el sistema.</summary>
    public DateTime FechaRegistro { get; set; }
}
