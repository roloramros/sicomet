using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace SiCoMet.Web.Data;

[Index(nameof(Numero), IsUnique = true)]
public class Tanque
{
    public int Id { get; set; }

    [Required]
    [MaxLength(50)]
    [Display(Name = "Número")]
    public string Numero { get; set; } = string.Empty;

    [Display(Name = "Producto")]
    public int? ProductoId { get; set; }
    public Producto? Producto { get; set; }

    // Alturas y diámetro en metros
    [Display(Name = "Altura de referencia (m)")]
    public decimal? AlturaReferencia { get; set; }
    [Display(Name = "Altura operacional (m)")]
    public decimal? AlturaOperacional { get; set; }
    [Display(Name = "Altura de máximo llenado (m)")]
    public decimal? AlturaMaximoLlenado { get; set; }
    [Display(Name = "Altura de fondaje (m)")]
    public decimal? AlturaFondaje { get; set; }
    [Display(Name = "Altura de la platina de medición (m)")]
    public decimal? AlturaPlatinaMedicion { get; set; }
    [Display(Name = "Altura de la corona del cono del fondo (m)")]
    public decimal? AlturaCoronaConoFondo { get; set; }
    [Display(Name = "Altura total de la pared (m)")]
    public decimal? AlturaTotalPared { get; set; }
    [Display(Name = "Diámetro nominal (m)")]
    public decimal? DiametroNominal { get; set; }

    [Display(Name = "Tipo de techo")]
    public TipoTecho? TipoTecho { get; set; }
    [Display(Name = "Tipo de fondo")]
    public TipoFondo? TipoFondo { get; set; }

    [Display(Name = "Cantidad de rolos")]
    public int? CantidadRolos { get; set; }

    // En kilogramos. Solo aplica si TipoTecho == Flotante
    [Display(Name = "Masa del techo flotante (kg)")]
    public decimal? MasaTechoFlotante { get; set; }

    [Display(Name = "Factor de volumen")]
    public decimal? FactorVolumen { get; set; }

    /// <summary>Historial de aforos. El estado del certificado se deriva del más reciente (AforoTanqueHelper).</summary>
    public List<AforoTanque> Aforos { get; set; } = new();
}
