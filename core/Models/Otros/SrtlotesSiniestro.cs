using System.ComponentModel.DataAnnotations;

namespace core.Models;

public partial class SrtLotesSiniestro
{
    public int Interno { get; set; }

    public string? RegistroTipo { get; set; }

    public double? SiniestroNro { get; set; }

    public string? Estado { get; set; }

    public string? Registro { get; set; }

    public int? EnvioFecha { get; set; }

    public byte? EnvioSecuencia { get; set; }

    [StringLength(2)]
    public string? MotivoBaja { get; set; }

    public double? NroSiniestroBaja { get; set; }

    [StringLength(2)]
    public string? TipoEnvio { get; set; }
}
