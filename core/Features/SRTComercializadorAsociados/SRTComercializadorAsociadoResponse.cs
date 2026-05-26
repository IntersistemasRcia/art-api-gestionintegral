namespace core.Features.SRTAsociados;

public class SRTComercializadorAsociadoResponse
{
    public int Interno { get; set; }

    public int SRTComercializadorInterno { get; set; }

    public string? Tipo { get; set; }

    public int AsociadoId { get; set; }

    public string? Descripcion { get; set; }

    public long CUIL { get; set; }

    public string? RazonSocial { get; set; }

    public DateTime? FechaBaja { get; set; }
}
