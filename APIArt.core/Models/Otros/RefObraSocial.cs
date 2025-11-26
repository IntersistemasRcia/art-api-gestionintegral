using APIArt.core.Models.Common;

namespace APIArt.core.Models;

public partial class RefObraSocial : BaseModel
{
    public double? Rnos { get; set; }

    public string? Denominacion { get; set; }

    public string? Sigla { get; set; }

    public string? Domicilio { get; set; }

    public string? Localidad { get; set; }

    public string? CP { get; set; }

    public string? Provincia { get; set; }

    public string? Telefono { get; set; }

    public string? OtrosTelefonos { get; set; }

    public string? EMail { get; set; }

    public string? Web { get; set; }

    public string? Organismo { get; set; }
}
