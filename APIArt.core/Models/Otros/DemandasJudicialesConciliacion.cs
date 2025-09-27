using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class DemandasJudicialesConciliacion
{
    public int Interno { get; set; }

    public int? DemandasJudicialesInterno { get; set; }

    public string? Caratula { get; set; }

    public string? SinSiniestro { get; set; }

    public double? SiniestroNumero { get; set; }

    public DateOnly? SiniestroFecha { get; set; }

    public double? CuilDni { get; set; }

    public double? Cuit { get; set; }

    public DateOnly? AudienciaConciliatoriaPrimeraFecha { get; set; }

    public string? MinisterioSecretariaCodigo { get; set; }

    public string? ConciliacionInstanciaExpedienteNumero { get; set; }

    public string? ConciliacionEstado { get; set; }

    public string? ConciliacionServicio { get; set; }

    public double? ConciliacionMonto { get; set; }

    public string? ConciliadorCodigo { get; set; }

    public string? ConciliadorApellido { get; set; }

    public string? ConciliadorNombre { get; set; }

    public string? ContingenciaReclamada1 { get; set; }

    public string? ContingenciaReclamada2 { get; set; }

    public string? ContingenciaReclamada3 { get; set; }

    public double? ReclamadoMonto { get; set; }

    public string? ReclamadoMontoIndeterminado { get; set; }

    public DateOnly? InstanciaConciliatoriaAudienciaCierreFecha { get; set; }

    public string? OperacionTipo { get; set; }

    public DateTime? IngresoFechaHora { get; set; }

    public DateTime? UltimaModificacionFechaHora { get; set; }
}
