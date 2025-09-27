using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class Notificacione
{
    public int Interno { get; set; }

    public int? ModuloInterno { get; set; }

    public string? Titulo { get; set; }

    public string? Comentario { get; set; }

    public DateOnly? VigenciaDesdeFecha { get; set; }

    public DateOnly? VigenciaHastaFecha { get; set; }
}
