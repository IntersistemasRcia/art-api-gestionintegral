using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class ReclamoConsultaDetalle
{
    public int Interno { get; set; }

    public int? ReclamoConsulta { get; set; }

    public DateTime? Ingreso { get; set; }

    public int? Medio { get; set; }

    public string? Asunto { get; set; }

    public string? Cuerpo { get; set; }

    public string? Movimiento { get; set; }

    public int? Operador { get; set; }

    public DateTime? Revision { get; set; }

    public string? CuerpoHtml { get; set; }

    public int? SectorInterno { get; set; }

    public int? OperadorReasigna { get; set; }
}
