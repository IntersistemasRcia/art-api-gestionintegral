using core.Models.Common;

namespace core.Models.SVCC;

public class SVCCDenunciasLog : BaseModel
{
    public int Interno { get; set; }

    public int SvccDenInterno { get; set; }

    public double Cuit { get; set; }

    public string? TipoProceso { get; set; }

    public DateTime? Fecha { get; set; }

    public string? Usuario { get; set; }

    public string? PayloadEnviado { get; set; }

    public string? PayloadRespuesta { get; set; }

    public string? ResultadoTecnico { get; set; }

    public string? EstadoFuncional { get; set; }

    public string? Observaciones { get; set; }
}
