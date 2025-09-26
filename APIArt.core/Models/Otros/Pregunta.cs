using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class Pregunta
{
    public int PreguntasId { get; set; }

    public string? Descripcion { get; set; }

    public string? Respuesta { get; set; }
}
