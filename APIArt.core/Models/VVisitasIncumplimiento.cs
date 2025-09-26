using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class VVisitasIncumplimiento
{
    public int Interno { get; set; }

    public int? VisitasInterno { get; set; }

    public double? EmpresaCuit { get; set; }

    public int? EstablecimientoNumero { get; set; }

    public int? MotivoInterno { get; set; }

    public DateOnly? NotificacionFecha { get; set; }

    public DateOnly? VerificacionFecha { get; set; }

    public DateOnly? RegularizacionFecha { get; set; }

    public DateOnly? RelevamientoFecha { get; set; }

    public string? Observaciones { get; set; }

    public string? EstabDescripcion { get; set; }

    public string? VEmplRazonSocial { get; set; }

    public int? VRefVisIncMotCodigo { get; set; }

    public string? VRefVisIncMotCategoria { get; set; }

    public string? VRefVisIncMotDescripcion { get; set; }

    public string? VRefVisIncMotNormativas { get; set; }

    public string? VRefVisIncMotCategoriaDescripcion { get; set; }
}
