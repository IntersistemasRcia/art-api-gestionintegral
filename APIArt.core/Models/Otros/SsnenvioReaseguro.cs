using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class SsnenvioReaseguro
{
    public int Interno { get; set; }

    public int? SsnenvPreConInterno { get; set; }

    public string? ReasegCoaseg { get; set; }

    public string? Compania { get; set; }

    public int? SsnreaInterno { get; set; }

    public int? SsnpreConInterno { get; set; }

    public int? SsntipCesInterno { get; set; }

    public int? SsnaseInterno { get; set; }

    public decimal? CuentaCorrienteAct { get; set; }

    public decimal? DepGarantiaAct { get; set; }

    public decimal? PrevisionIncobrable { get; set; }

    public decimal? OtrosConceptosAct { get; set; }

    public decimal? CuentaCorrientePas { get; set; }

    public decimal? PrimaReinstalacion { get; set; }

    public decimal? MindepAdevengar { get; set; }

    public decimal? DepoGarantiaPas { get; set; }

    public decimal? OtrosConceptosPas { get; set; }

    public decimal? SiniestrosPenCargoReaseg { get; set; }
}
