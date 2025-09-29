using APIArt.core.Vms;
using MediatR;
using System.Text.Json.Serialization;

namespace APIArt.logic.Features.FormulariosRGRL.Commands.Update;

public class FormRGRLUpdateCommand : IRequest<FormularioRGRLVm>
{
    [JsonIgnore]
    public int Interno { get; set; }
    public int InternoFormulario { get; set; }
    public int InternoEstablecimiento { get; set; }
    public DateTime? CreacionFechaHora { get; set; }
    public DateTime? CompletadoFechaHora { get; set; }
    public DateTime? NotificacionFecha { get; set; }
    public IList<RespuestaCuestionarioVm>? RespuestasCuestionario { get; set; }
    public IList<RespuestaGremioVm>? RespuestasGremio { get; set; }
    public IList<RespuestaContratistaVm>? RespuestasContratista { get; set; }
    public IList<RespuestaResponsableVm>? RespuestasResponsable { get; set; }
    public int InternoPresentacion { get; set; }
    public DateTime? FechaSRT { get; set; }
}
