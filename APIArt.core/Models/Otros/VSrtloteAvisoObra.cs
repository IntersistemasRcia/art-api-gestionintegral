using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class VSrtloteAvisoObra
{
    public int Interno { get; set; }

    public int? AvisoObraInterno { get; set; }

    public short? ObraNumero { get; set; }

    public string? RegistroTipo { get; set; }

    public DateOnly? ModificacionFecha { get; set; }

    public DateOnly? EnvioFecha { get; set; }

    public byte? EnvioSecuencia { get; set; }

    public string? Estado { get; set; }

    public string? Registro { get; set; }

    public string? Registro1 { get; set; }

    public string? ArchivoNombre { get; set; }

    public string? ArchivoDescripcion { get; set; }

    public string? Estado1 { get; set; }

    public double? AviObrEmpleadorCuit { get; set; }

    public string? AviObrEmpleadorRazonSocial { get; set; }

    public int? AviObrSuperficie { get; set; }

    public byte? AviObrPlantas { get; set; }

    public string? Direccion { get; set; }
}
