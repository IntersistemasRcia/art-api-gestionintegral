using APIArt.core.Models.Common;

namespace APIArt.core.Models.FormulariosRGRL;

public partial class Cuestionario : BaseModel
{
    public int? InternoSeccion { get; set; }

    public int? Orden { get; set; }

    public int? Codigo { get; set; }

    public string? Pregunta { get; set; }

    public string? Comentario { get; set; }

    public int? BajaFecha { get; set; }

    public bool? BreakPdf { get; set; }
}
