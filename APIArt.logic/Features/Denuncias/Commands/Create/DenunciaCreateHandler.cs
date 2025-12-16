using APIArt.core.Contracts;
using APIArt.core.Models.Denuncias;
using APIArt.core.Vms;
using APIArt.logic.Helpers;
using AutoMapper;
using MediatR;

namespace APIArt.logic.Features.Denuncias.Commands.Create;

public class DenunciaCreateHandler : IRequestHandler<DenunciaCreateCommand, DenunciaVm>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IMapper mapper;

    public DenunciaCreateHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        this.unitOfWork = unitOfWork;
        this.mapper = mapper;
    }

    public async Task<DenunciaVm> Handle(DenunciaCreateCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var record = mapper.Map<Denuncia>(request);

            await unitOfWork.BeginTransactionAsync();

            var last = await unitOfWork.Repository<Denuncia>().GetLastInternoAsync(x => x.DenunciaNro < 9000000);

            record.DenunciaNro = last.DenunciaNro + 1;
            record.DenunciaSiniestros = new List<DenunciaSiniestro>
            {
                new DenunciaSiniestro
                {
                    Denuncia = record.DenunciaNro.Value,
                    Descripcion = request.Descripcion,
                    SiniestroFecha = DateTimeHelper.ToClarionDate(request.FechaHoraSiniestro),
                    SiniestroHora = DateTimeHelper.ToClarionTime(request.FechaHoraSiniestro),
                    EnViaPublica = request.EnViaPublica,
                    Roam = request.Roam,
                    RoamNumero = request.RoamNumero,
                    RoamAnio = (short) request.RoamAnio,
                    RoamInterno = (short)request.RoamInterno,
                    Estado = "Pendiente"
                }
            };

            //Contacto inicial
            record.DenunciaContactoInicial.Telefono = request.Telefono;
            record.DenunciaContactoInicial.ApellidoNombres = request.ApellidoNombres;
            record.DenunciaContactoInicial.RelacionConFamiliar = request.RelacionConFamiliar;
            record.DenunciaContactoInicial.TipoDenuncia = request.TipoDenuncia;
            record.DenunciaContactoInicial.TipoSiniestro = request.TipoSiniestro;

            //Estado Trabajador
            record.DenunciaEstadoTrabajador.ContextoDenuncia = request.ContextoDenuncia;
            record.DenunciaEstadoTrabajador.EstaConsciente = request.EstaConsciente;
            record.DenunciaEstadoTrabajador.Color = request.Color;
            record.DenunciaEstadoTrabajador.Habla = request.Habla;
            record.DenunciaEstadoTrabajador.Gravedad = request.Gravedad;
            record.DenunciaEstadoTrabajador.Respira = request.Respira;
            record.DenunciaEstadoTrabajador.Observaciones = request.Observaciones;
            record.DenunciaEstadoTrabajador.TieneHemorragia = request.TieneHemorragia;

            await unitOfWork.Repository<Denuncia>().AddAsync(record);

            await unitOfWork.CommitAsync();

            return mapper.Map<DenunciaVm>(record);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.InnerException?.Message);
            throw;
        }
        

    }
}
