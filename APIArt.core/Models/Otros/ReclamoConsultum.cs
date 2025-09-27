using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class ReclamoConsultum
{
    public int Interno { get; set; }

    public int? Operador { get; set; }

    public int? Origen { get; set; }

    public int? Tramite { get; set; }

    public int? Tema { get; set; }

    public int? Categoria { get; set; }

    public int? Contacto { get; set; }

    public DateTime? Apertura { get; set; }

    public DateTime? Cierre { get; set; }

    public double? Siniestro { get; set; }

    public int? ContactoDomicilioInterno { get; set; }
}
