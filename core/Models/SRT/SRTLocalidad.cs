using core.Models.Common;

namespace core.Models;

public partial class SRTLocalidad : BaseModel
{    
    public string Nombre { get; set; } = null!;

    public int ProvinciaDgi { get; set; }

    public int ProvinciaId { get; set; }

    public string? Codigo { get; set; } = null!;

    public string? NombreProvincia { get; set; }

    public string? NombreCompleto { get; set; }

    public int? CodPostal { get; set; }

    //public int? SRTProvinciaInterno { get; set; }

    public SRTProvincia? SRTProvincia { get; set; }
}
