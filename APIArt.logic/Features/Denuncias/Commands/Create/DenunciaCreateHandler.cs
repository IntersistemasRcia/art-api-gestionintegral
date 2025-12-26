using APIArt.core.Contracts;
using APIArt.core.Models.Denuncias;
using APIArt.core.Vms;
using APIArt.logic.Helpers;
using ArtApiGestionIntegral.core.Vms;
using AutoMapper;
using MediatR;
using System.Globalization;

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
            record.DenunciaContactoInicial = new();
            record.DenunciaContactoInicial.Telefono = request.ConIniTelefono;
            record.DenunciaContactoInicial.ApellidoNombres = request.ConIniApellidoNombres;
            record.DenunciaContactoInicial.RelacionConFamiliar = request.ConIniRelacionConFamiliar;
            record.DenunciaContactoInicial.TipoDenuncia = request.ConIniTipoDenuncia;
            record.DenunciaContactoInicial.TipoSiniestro = request.ConIniTipoSiniestro;
            record.DenunciaContactoInicial.CodLocalidad = request.ConIniCodLocalidad;
            record.DenunciaContactoInicial.CodPostal = request.ConIniCodPostal;
            record.DenunciaContactoInicial.Localidad = request.ConIniLocalidad;

            //Estado Trabajador
            record.DenunciaEstadoTrabajador = new();
            record.DenunciaEstadoTrabajador.ContextoDenuncia = request.EstTrabContextoDenuncia;
            record.DenunciaEstadoTrabajador.EstaConsciente = request.EstTrabEstaConsciente;
            record.DenunciaEstadoTrabajador.Color = request.EstTrabColor;
            record.DenunciaEstadoTrabajador.Habla = request.EstTrabHabla;
            record.DenunciaEstadoTrabajador.Gravedad = request.EstTrabGravedad;
            record.DenunciaEstadoTrabajador.Respira = request.EstTrabRespira;
            record.DenunciaEstadoTrabajador.Observaciones = request.EstTrabObservaciones;
            record.DenunciaEstadoTrabajador.TieneHemorragia = request.EstTrabTieneHemorragia;
            record.DenunciaEstadoTrabajador.VerificaContactoInicial = request.EstTrabVerificaContactoInicial;
            record.DenunciaEstadoTrabajador.PrestadorTraslado = request.EstTrabPrestadorTraslado;

            await unitOfWork.Repository<Denuncia>().AddAsync(record);

            var data = mapper.Map<DenunciaVm>(record);

            //Denuncia Instancia e Imagenes
            var denunciaInstancia = new DenunciaInstancia()
            {
                Denuncia = record.DenunciaNro.Value,
                FechaHora = DateTime.Now,
                TipoInstancia = "NotificacionDenuncia",
                Comentario = "Denuncia creada desde sistema APIArt",
                AutorizacionEstado = string.Empty
            };
            
            record.DenunciaInstancia = [];
            record.DenunciaInstancia.Add(denunciaInstancia);
            await unitOfWork.Repository<DenunciaInstancia>().AddAsync(denunciaInstancia);

            if (request.DenunciaInstanciaImagenes.Count > 0)
            {
                var denunciaInstanciaImagenes = mapper.Map<List<DenunciaInstanciaImagen>>(request.DenunciaInstanciaImagenes);
                foreach (var imagen in denunciaInstanciaImagenes)
                {
                    imagen.InternoRefDenImgTipo = 0;
                    await unitOfWork.Repository<DenunciaInstanciaImagen>().AddAsync(imagen);
                }

                data.DenunciaInstanciaImagenes = mapper.Map<List<DenunciaInstanciaImagenVm>>(denunciaInstanciaImagenes);
            }            

            //Commit
            await unitOfWork.CommitAsync();                       

            return data;
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.InnerException?.Message);
            throw;
        }
        

    }
}
