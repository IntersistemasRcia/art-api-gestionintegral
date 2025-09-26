using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class RespuestasResponsable
{
    public int Interno { get; set; }

    public int? InternoRespuestaFormulario { get; set; }

    public double? Cuit { get; set; }

    public string? Responsable { get; set; }

    public string? Cargo { get; set; }

    public byte? Representacion { get; set; }

    public byte? EsContratado { get; set; }

    public string? TituloHabilitante { get; set; }

    public string? Matricula { get; set; }

    public string? EntidadOtorganteTitulo { get; set; }

    public string? EstadoAccion { get; set; }

    public int? EstadoFecha { get; set; }

    public string? EstadoSituacion { get; set; }

    public byte? BajaMotivo { get; set; }

    public int? Renglon { get; set; }
}
