using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class VVisita
{
    public int Interno { get; set; }

    public double? EmpresaCuit { get; set; }

    public int? EstablecimientoNumero { get; set; }

    public string? Actividad { get; set; }

    public int? VisitaFecha { get; set; }

    public string? PersonaContactada { get; set; }

    public string? Telefono { get; set; }

    public string? Correo { get; set; }

    public double? PreventorCuit { get; set; }

    public int? ViaticosFecha { get; set; }

    public double? Kms { get; set; }

    public byte? IncluyeCapacitacion { get; set; }

    public string? Observaciones { get; set; }

    public int? UsuarioInterno { get; set; }

    public int? Origen { get; set; }

    public string? EstabDescripcion { get; set; }

    public string? VEmplRazonSocial { get; set; }

    public string? VPrevRazonSocial { get; set; }
}
