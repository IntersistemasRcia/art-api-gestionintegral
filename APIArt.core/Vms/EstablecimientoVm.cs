namespace APIArt.core.Vms;

public class EstablecimientoVm
{
    public virtual int Interno { get; set; }
    public virtual double CUIT { get; set; }
    public virtual int NroSucursal { get; set; }
    public virtual string? Nombre { get; set; }
    public virtual string? DomicilioCalle { get; set; }
    public virtual string? DomicilioNro { get; set; }
    public virtual int Superficie { get; set; }
    public virtual int CantTrabajadores { get; set; }
    public virtual string? EstadoAccion { get; set; }
    public virtual int EstadoFecha { get; set; }
    public virtual string? EstadoSituacion { get; set; }
    public virtual byte BajaMotivo { get; set; }
    //public virtual string? CodLocalidadSRT { get; set; }
    public virtual string? Localidad { get; set; }
    public virtual string? Provincia { get; set; }
    public virtual int Codigo { get; set; }
    public virtual int Numero { get; set; }
    public virtual string? Descripcion { get; set; }
    public virtual int CodEstabEmpresa { get; set; }
	public virtual int CIIU { get; set; }
    public virtual int CIIU2 { get; set; }

    public int CP { get; set; }
}
