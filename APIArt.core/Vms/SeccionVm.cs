using APIArt.core.Models.Common;

namespace APIArt.core.Vms;

public class SeccionVm : BaseModel
{
    public int? InternoFormulario { get; set; }

    public int? Orden { get; set; }

    public string? Descripcion { get; set; }

    public byte? TieneNoAplica { get; set; }

    public string? Comentario { get; set; }

    public int? Pagina { get; set; }

    public byte? Baja { get; set; }

    public string? Planilla { get; set; }

    public bool? BreakPdf { get; set; }

    public List<CuestionarioVm>? Cuestionarios { get; set; }
}
