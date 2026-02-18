namespace APIArt.core.Vms;

public class EmpleadorTrabajadorVm
{
    public int Interno { get; set; }

    public double CUIT { get; set; }

    public string? EmpresaRazonSocial { get; set; }

    public double CUIL { get; set; }

    public string? Nombre { get; set; }

    public int Periodo { get; set; }

    public string OrigenTipo { get; set; } = null!;

    public int? OrigenInterno { get; set; }

    public DateTime? AltaFechaHora { get; set; }
}
