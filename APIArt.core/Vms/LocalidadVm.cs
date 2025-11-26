using APIArt.core.Models;

namespace APIArt.core.Vms;

public class LocalidadVm
{
    public int Interno { get; set; }

    public int? Codigo { get; set; }

    public string? Nombre { get; set; }

    public int? CodPostal { get; set; }

    public int? Provincia { get; set; }

    public string? ProvinciaDescripcion { get; set; }

    public string? LitProvincia { get; set; }

    public string? NombreCompleto { get; set; }

    public string? Tipo { get; set; }
}
