namespace core.Vms;

public class AfiliadoVm
{
    public int Interno { get; set; }

    public double? Cuil { get; set; }

    public string? DocTipo { get; set; }

    public double? DocNumero { get; set; }

    public string Nombre { get; set; } = null!;

    public DateOnly? FechaNacimiento { get; set; }

    public int? Nacionalidad { get; set; }

    public string? Sexo { get; set; }

    public string? DomicilioCalle { get; set; }

    public string? DomicilioNro { get; set; }

    public string? DomicilioPiso { get; set; }

    public string? DomicilioDpto { get; set; }

    public string? DomicilioEntreCalle1 { get; set; }

    public string? DomicilioEntreCalle2 { get; set; }

    public string? CodLocalidadSrt { get; set; }

    public int? CodLocalidadPostal { get; set; }

    public string? Telefono { get; set; }

    public string? EstadoCivil { get; set; }

    public string? EMail { get; set; }

    public int? ObraSocial { get; set; }

    public string? Comentario { get; set; }

    public string? CodLocalidadSRT { get; set; }

    public string? Localidad { get; set; }

    public string? Pais { get; set; }

    public string? Empresa { get; set; }

    public double? CUITEmpresa { get; set; }

    public int? NroContrato { get; set; }
}
