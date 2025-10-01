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
    public int InternoPresentacion { get; set; }
    public DateTime? FechaSRT { get; set; }
    public List<RespuestaCuestionarioUpdateCommand>? RespuestasCuestionario { get; set; }
    public List<RespuestaGremioUpdateCommand>? RespuestasGremio { get; set; }
    public List<RespuestaContratistaUpdateCommand>? RespuestasContratista { get; set; }
    public List<RespuestaResponsableUpdateCommand>? RespuestasResponsable { get; set; }   
}

public class RespuestaContratistaUpdateCommand
{
    public int InternoRespuestaFormulario { get; set; }
    public double CUIT { get; set; }
    public string? Contratista { get; set; }
    public string? EstadoAccion { get; set; }
    public int EstadoFecha { get; set; }
    public string? EstadoSituacion { get; set; }
    public int BajaMotivo { get; set; }
    public int Renglon { get; set; }
}

public class RespuestaCuestionarioUpdateCommand
{
    public virtual int InternoCuestionario { get; set; }
    public virtual int InternoRespuestaFormulario { get; set; }
    public virtual string? Respuesta { get; set; }
    public virtual int FechaRegularizacion { get; set; }
    public virtual string? Observaciones { get; set; }
    public virtual DateTime? FechaRegularizacionNormal { get; set; }
    public virtual string? EstadoAccion { get; set; }
    public virtual int EstadoFecha { get; set; }
    public virtual string? EstadoSituacion { get; set; }
    public virtual int BajaMotivo { get; set; }
}

public class RespuestaGremioUpdateCommand
{
    public int InternoRespuestaFormulario { get; set; }
    public int Legajo { get; set; }
    public string? Nombre { get; set; }
    public string? EstadoAccion { get; set; }
    public int EstadoFecha { get; set; }
    public string? EstadoSituacion { get; set; }
    public int BajaMotivo { get; set; }
    public int Renglon { get; set; }
}

public class RespuestaResponsableUpdateCommand
{
    public virtual int InternoRespuestaFormulario { get; set; }
    public virtual double CUIT { get; set; }
    public virtual string? Responsable { get; set; }
    public virtual string? Cargo { get; set; }
    public virtual int Representacion { get; set; }
    public virtual byte EsContratado { get; set; }
    public virtual string? TituloHabilitante { get; set; }
    public virtual string? Matricula { get; set; }
    public virtual string? EntidadOtorganteTitulo { get; set; }
    public virtual string? EstadoAccion { get; set; }
    public virtual int EstadoFecha { get; set; }
    public virtual string? EstadoSituacion { get; set; }
    public virtual int BajaMotivo { get; set; }
    public virtual int Renglon { get; set; }
}
