namespace APIArt.core.Vms;

public class RespuestaResponsableVm
{
    public virtual int Interno { get; set; }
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
