using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class DemandasJudicialesActuacionesProfesionale
{
    public int Interno { get; set; }

    public int? DemandasJudicialesInterno { get; set; }

    public string? SecloNumeroMediacionPrevia { get; set; }

    public string? ExpedienteJudicialNumero { get; set; }

    public string? ProfesionalId { get; set; }

    public string? ProfesionalTipo { get; set; }

    public double? ProfesionalCuit { get; set; }

    public string? ProfesionalMatricula { get; set; }

    public string? ProfesionalApellido { get; set; }

    public string? ProfesionalNombre { get; set; }

    public string? DomicilioConstituido { get; set; }

    public string? EstudioJuridico { get; set; }

    public string? OperacionTipo { get; set; }

    public DateTime? IngresoFechaHora { get; set; }

    public DateTime? UltimaModificacionFechaHora { get; set; }
}
