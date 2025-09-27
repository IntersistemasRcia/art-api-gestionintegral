using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class ExamenesPeriodico
{
    public int Interno { get; set; }

    public int? LoteNro { get; set; }

    public int? SubLoteNro { get; set; }

    public DateTime? Creacion { get; set; }

    public int? FormulariosRarinterno { get; set; }

    public DateOnly? ContratoInicio { get; set; }

    public DateOnly? EmpleadorAlerta { get; set; }

    public DateOnly? EmpleadorNotificacion { get; set; }

    public DateOnly? Realizacion { get; set; }

    public int? RefPrestadorInterno { get; set; }

    public string? Estado { get; set; }

    public int? CantidadTrabajadoresExpuestos { get; set; }

    public DateOnly? Citacion { get; set; }

    public DateOnly? InformacionResultados { get; set; }
}
