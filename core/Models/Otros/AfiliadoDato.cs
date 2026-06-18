using core.Models.Common;

namespace core.Models;

public partial class AfiliadoDato : BaseModel
{
    public double CUIL { get; set; }

    public string DocTipo { get; set; } = string.Empty;

    public double DocNumero { get; set; }

    public string? Nombre { get; set; } = null!;

    public DateOnly? FechaNacimiento { get; set; }

    public int? Nacionalidad { get; set; }

    public RefPais? Pais { get; set; }

    public string? Sexo { get; set; }

    public string? DomicilioCalle { get; set; }

    public string? DomicilioNro { get; set; }

    public string? DomicilioPiso { get; set; }

    public string? DomicilioDpto { get; set; }

    public string? DomicilioEntreCalle1 { get; set; }

    public string? DomicilioEntreCalle2 { get; set; }

    public string? CodLocalidadSrt { get; set; }

    public int? CodLocalidadPostal { get; set; }

    public string? Telefono { get; set; }

    public string? EstadoCivil { get; set; }

    public string? EMail { get; set; }

    public int? ObraSocial { get; set; }

    public string? Comentario { get; set; }
}
