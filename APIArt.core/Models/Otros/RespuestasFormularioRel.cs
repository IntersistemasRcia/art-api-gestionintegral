using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class RespuestasFormularioRel
{
    public int Interno { get; set; }

    public int? InternoRespuestaFormularioOriginal { get; set; }

    public int? InternoRespuestaFormularioNuevo { get; set; }
}
