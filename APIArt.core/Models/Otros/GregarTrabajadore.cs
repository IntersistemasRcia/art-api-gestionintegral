using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class GregarTrabajadore
{
    public double? Cuil { get; set; }

    public string? Nombre { get; set; }

    public string? DocTipo { get; set; }

    public double? DocNumero { get; set; }

    public DateOnly? FechaNacimiento { get; set; }

    public int? Nacionalidad { get; set; }

    public string? Sexo { get; set; }

    public string? DomicilioCalle { get; set; }

    public int? CodLocalidadPostal { get; set; }

    public string? Comentario { get; set; }
}
