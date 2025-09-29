using APIArt.core.Vms;
using MediatR;

namespace APIArt.logic.Features.FormulariosRAR.Commands.Create;

public class FormRARCreateCommand : IRequest<FormularioRARVm>
{
    public virtual int CantTrabajadoresExpuestos { get; set; }
    public virtual int CantTrabajadoresNoExpuestos { get; set; }
    public virtual DateTime FechaCreacion { get; set; }
    public virtual DateTime? FechaPresentacion { get; set; }
    public virtual int InternoPresentacion { get; set; }
    public virtual int InternoEstablecimiento { get; set; }
    public virtual List<FormRARDetalleCreateCommand> FormulariosRARDetalle { get; set; } = new();
}

public class FormRARDetalleCreateCommand
{
    public int InternoFormulariosRar { get; set; }

    public double CUIL { get; set; }

    public string? Nombre { get; set; } = null!;

    public string? SectorTarea { get; set; } = null!;

    public DateTime FechaIngreso { get; set; }

    public byte HorasExposicion { get; set; }

    public DateTime? FechaUltimoExamenMedico { get; set; }

    public int? CodigoAgente { get; set; }

    public DateTime? FechaInicioExposicion { get; set; }

    public DateTime? FechaFinExposicion { get; set; }
}
