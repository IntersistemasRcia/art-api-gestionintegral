using APIArt.core.Models.Common;

namespace APIArt.core.Models.FormulariosRAR;

public partial class FormularioRAR : BaseModel
{
    public int InternoEstablecimiento { get; set; }

    public RefEstablecimiento? RefEstablecimiento { get; set; }

    public int CantTrabajadoresExpuestos { get; set; }

    public int CantTrabajadoresNoExpuestos { get; set; }

    public DateTime FechaCreacion { get; set; }

    public DateTime? FechaPresentacion { get; set; }

    public int? InternoPresentacion { get; set; }

    public List<FormularioRARDetalle> FormularioRARDetalle { get; set; } = new ();
}
