namespace APIArt.core.Vms;

public class DenunciaGetAllVm
{
    public int Interno { get; set; }

    public int NroPreDenuncia { get; set; }

    public int? DenunciaNro { get; set; }

    public double? AfiCuil { get; set; }

    public string? AfiNombre { get; set; }

    public double? SiniestroNro { get; set; }

    public string? SiniestroTipo { get; set; }

    public double? EmpleadoCuil { get; set; }    

    public string? EmpleadoNombre { get; set; }

    public double EmpleadorCUIT { get; set; }

    public string? EmpleadorRazonSocial { get; set; }

    public int EmpleadorPoliza { get; set; }

    public string? Estado { get; set; }
}
