using core.Models.Common;
using System.Reflection;

namespace core.Models;

public class Notificacion : BaseModel
{
    public int? ModuloInterno { get; set; }

    public Modulo? Modulos { get; set; }

    public string? Titulo { get; set; }

    public string? Comentario { get; set; }

    public DateOnly? VigenciaDesdeFecha { get; set; }

    public DateOnly? VigenciaHastaFecha { get; set; }
}
