using APIArt.core.Models.Common;

namespace APIArt.core.Models;

public partial class RefLocalidad : BaseModel
{
    public int? Codigo { get; set; }

    public string? Nombre { get; set; }

    public int? CodPostal { get; set; }

    public int? Provincia { get; set; }

    public SRTProvincia? SRTProvincia { get; set; }

    public string? LitProvincia { get; set; }

    public string? NombreCompleto { get; set; }

    public string? Tipo { get; set; }
}
