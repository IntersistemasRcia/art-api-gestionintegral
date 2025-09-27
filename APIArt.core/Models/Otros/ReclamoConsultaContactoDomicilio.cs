using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class ReclamoConsultaContactoDomicilio
{
    public int Interno { get; set; }

    public int? ContactoInterno { get; set; }

    public int? ProvinciaInterno { get; set; }

    public int? LocalidadInterno { get; set; }

    public string? Direccion { get; set; }
}
