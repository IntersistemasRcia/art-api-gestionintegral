namespace APIArt.core.Vms;

public class DenunciaGetAllVm
{
    public int Interno { get; set; }

    public int? DenunciaNro { get; set; }

    public double? SiniestroNro { get; set; }

    public string? SiniestroTipo { get; set; }

    public double? EmpCuit { get; set; }

    public double? EmpPoliza { get; set; }

    public string? EmpRazonSocial { get; set; }
}
