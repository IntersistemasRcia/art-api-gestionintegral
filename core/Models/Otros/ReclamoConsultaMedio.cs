using System;
using System.Collections.Generic;

namespace core.Models;

public partial class ReclamoConsultaMedio
{
    public int Interno { get; set; }

    public int? Contacto { get; set; }

    public string? Tipo { get; set; }

    public string? Direccion { get; set; }
}
