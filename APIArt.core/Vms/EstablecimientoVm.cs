namespace APIArt.core.Vms;

public class EstablecimientoVm
{
    public int Interno { get; set; }

    public double CUIT { get; set; }

    public int NroSucursal { get; set; }

    public string? Nombre { get; set; }

    public string? DomicilioCalle { get; set; }

    public string? DomicilioNro { get; set; }

    public string? DomicilioPiso { get; set; }

    public string? DomicilioDpto { get; set; }

    public string? DomicilioEntreCalle1 { get; set; }

    public string? DomicilioEntreCalle2 { get; set; }

    public string? CodLocalidadSrt { get; set; }

    public int? CodLocalidadPostal { get; set; }

    public int Superficie { get; set; }

    public int CantTrabajadores { get; set; }

    public string? EstadoAccion { get; set; }

    public int EstadoFecha { get; set; }

    public string? EstadoSituacion { get; set; }

    public byte BajaMotivo { get; set; }
    //public string? CodLocalidadSRT { get; set; }
    public string? Localidad { get; set; }

    public string? Provincia { get; set; }

    public int Codigo { get; set; }

    public int Numero { get; set; }

    public string? Descripcion { get; set; }

    public int CodEstabEmpresa { get; set; }

	public int CIIU { get; set; }

    public int CIIU2 { get; set; }

    public int CP { get; set; }

    public string? Email { get; set; }

    public string? Telefono { get; set; }

    public int? SRTLocalidadInterno { get; set; }
}
