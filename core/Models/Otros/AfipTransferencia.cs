using core.Models.Common;

namespace core.Models;

public partial class AfipTransferencia : BaseModel
{   
    public int? IdArchivo { get; set; }

    public string? OrganismoDestino { get; set; }

    public string? CodConcepto { get; set; }

    public double? Importe { get; set; }

    public string? IndDbCr { get; set; }

    public int? FechProc { get; set; }

    public int? FechRecaudacion { get; set; }

    public double? CuitContribuyente { get; set; }

    public int? Periodo { get; set; }

    public double? IdTransferencia { get; set; }

    public double? CuilTrabajador { get; set; }

    public string? Banco { get; set; }

    public string? CodSucursal { get; set; }

    public double? ImporteSigno { get; set; }

    public int? PeriodoPago { get; set; }

    public int? AFIPArchivoTransferenciasInterno { get; set; }
}
