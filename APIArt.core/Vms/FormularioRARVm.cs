namespace APIArt.core.Vms;

public class FormularioRARVm
{
    public int Interno { get; set; }

    public double CUIT { get; set; }

    public string? RazonSocial { get; set; }

    public string? Direccion { get; set; }

    public string? Estado { get; set; }

    public DateTime FechaCreacion { get; set; }

    public DateTime? FechaPresentacion { get; set; }

    public int InternoEstablecimiento { get; set; }

    public int CantTrabajadoresExpuestos { get; set; }

    public int CantTrabajadoresNoExpuestos { get; set; }

    public List<FormularioRARDetalleVm>? FormularioRARDetalle { get; set; } = new();
}
