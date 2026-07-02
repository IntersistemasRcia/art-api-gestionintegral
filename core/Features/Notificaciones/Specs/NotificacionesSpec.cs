using core.Models;
using core.Specification;
using Microsoft.EntityFrameworkCore;

namespace core.Features.Notificaciones.Specs;

public class NotificacionesSpec : BaseSpecification<Notificacion>
{
    public NotificacionesSpec(int? modulo)
        : base(x => (!modulo.HasValue || x.ModuloInterno == modulo)) // con esto busco todas las notificaciones de un determinado modulo
    {
        AddInclude(n => n.Include(y => y.Modulos));
    }
    public NotificacionesSpec(int pId) : base(x => x.Interno == pId)
    {
        AddInclude(n => n.Include(y => y.Modulos));
    }
}
