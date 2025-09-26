using APIArt.core.Models.Common;

namespace APIArt.Vms;

public class FormularioVm : BaseModel
{
    public string? Descripcion { get; set; }

    public byte? CantidadGremios { get; set; }

    public byte? CantidadContratistas { get; set; }

    public byte? CantidadResponsables { get; set; }

    public byte? Decreto { get; set; }

    public List<SeccionVm>? Secciones { get; set; } = new();
}
