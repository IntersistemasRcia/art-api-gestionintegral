using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class SrtpublicacionesCiiu
{
    public int Interno { get; set; }

    public int Ciiu { get; set; }

    public string Descripcion { get; set; } = null!;

    public string Formulario { get; set; } = null!;
}
