using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class RefNominaTrabajadore
{
    public int Interno { get; set; }

    public double? TrabajadorCuil { get; set; }

    public double? EmpleadorCuit { get; set; }

    public int? EstablecimientoNumero { get; set; }

    public DateOnly? TrabajoIngresoFecha { get; set; }

    public DateOnly? TrabajoBajaFecha { get; set; }

    public float? TrabajoSalario { get; set; }

    public string? TrabajoModalidad { get; set; }

    public string? TrabajoCategoria { get; set; }

    public string? TrabajoHorario { get; set; }

    public string? TrabajoTarea { get; set; }

    public string? TrabajoEsencial { get; set; }
}
