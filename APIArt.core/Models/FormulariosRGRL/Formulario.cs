using APIArt.core.Models.Common;

namespace APIArt.core.Models.FormulariosRGRL;

public partial class Formulario : BaseModel
{
    public string? Descripcion { get; set; }

    public byte? CantidadGremios { get; set; }

    public byte? CantidadContratistas { get; set; }

    public byte? CantidadResponsables { get; set; }

    public byte? Decreto { get; set; }

    public List<Seccion>? Secciones { get; set; } = new ();
}
