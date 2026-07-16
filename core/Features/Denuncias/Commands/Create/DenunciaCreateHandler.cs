using core.Contracts;
using core.Models.Denuncias;
using core.Vms;
using AutoMapper;
using Dapper;
using MediatR;
using System.Globalization;
using core.Helpers;

namespace core.Features.Denuncias.Commands.Create;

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
            var par_Numeracion = await unitOfWork.ARTAuthConnection.QueryFirstOrDefaultAsync<string>("SELECT paraEnt.Valor FROM Parametros par INNER JOIN ParametrosEntidades paraEnt ON par.Id = paraEnt.ParametroId WHERE par.Nombre = 'Numero_Denuncia_Web'");

            await unitOfWork.BeginTransactionAsync();

            //var last = await unitOfWork.Repository<Denuncia>().GetLastInternoAsync(x => x.DenunciaNro < 9000000);
            var last = await unitOfWork.SqlConnection.QueryFirstOrDefaultAsync<int>($"SELECT ISNULL(MAX(DenunciaNro), {int.Parse(par_Numeracion)}) FROM Denuncia WHERE DenunciaNro > {int.Parse(par_Numeracion)}", transaction: unitOfWork.DbTransaction);

            //var dateTimeNow = DateTime.Now;
            record.DenunciaNro = last + 1;


            //record.NroPreDenuncia = request.Estado == "Borrador" ? 0 : await unitOfWork.SqlConnection.QueryFirstOrDefaultAsync<int>("SELECT ISNULL(MAX(NroPreDenuncia), 0) + 1 FROM Denuncia", transaction: unitOfWork.DbTransaction);
            record.NroPreDenuncia = !request.NroPreDenuncia.HasValue ? await unitOfWork.SqlConnection.QueryFirstOrDefaultAsync<int>("SELECT ISNULL(MAX(NroPreDenuncia), 0) + 1 FROM Denuncia", transaction: unitOfWork.DbTransaction) : request.NroPreDenuncia.Value;

            record.DenunciaSiniestros = new List<DenunciaSiniestro>
            {
                new DenunciaSiniestro
                {
                    Denuncia = record.DenunciaNro.Value,
                    Descripcion = request.Descripcion,
                    SiniestroFecha = request.FechaHoraSiniestro.HasValue ? DateTimeHelper.ToClarionDate(request.FechaHoraSiniestro.Value) : (int?)null,
                    SiniestroHora = request.FechaHoraSiniestro.HasValue ? DateTimeHelper.ToClarionTime(request.FechaHoraSiniestro.Value) : (int?)null,
                    EnViaPublica = request.EnViaPublica,
                    Roam = request.Roam,
                    RoamNumero = request.RoamNumero,
                    RoamAnio = (short) request.RoamAnio,
                    RoamInterno = (short)request.RoamInterno,
                    Estado = request.Estado,
                    TomaConocimientoFecha = request.FechaHoraTomaConocimientoSiniestro.HasValue ? DateTimeHelper.ToClarionDate(request.FechaHoraTomaConocimientoSiniestro.Value) : (int?)null,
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
            record.DenunciaContactoInicial.DomicilioCalle = request.ConIniDomicilioCalle;
            record.DenunciaContactoInicial.DomicilioNumero = request.ConIniDomicilioNumero;
            record.DenunciaContactoInicial.DomicilioPiso = request.ConIniDomicilioPiso;
            record.DenunciaContactoInicial.DomicilioDepartamento = request.ConIniDomicilioDepartamento;
            record.DenunciaContactoInicial.DomicilioEntreCalle = request.ConIniDomicilioEntreCalle;
            record.DenunciaContactoInicial.DomicilioYCalle = request.ConIniDomicilioYCalle;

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

            //Denuncia Instancia e Imagenes
            var denunciaInstancia = new DenunciaInstancia()
            {
                Denuncia = record.DenunciaNro.Value,
                FechaHora = DateTime.Now,
                TipoInstancia = "NotificacionDenuncia",
                Comentario = "Denuncia creada desde sistema APIArt",
                AutorizacionEstado = string.Empty,
                DenunciaInstanciaImagenes = new List<DenunciaInstanciaImagen>()
            };

            record.DenunciaInstancia = [];            
            foreach (var imagen in request.DenunciaInstanciaImagenes)
            {
                var denunciaInstanciaImagen = mapper.Map<DenunciaInstanciaImagen>(imagen);

                denunciaInstanciaImagen.InternoRefDenImgTipo = 0;
                denunciaInstanciaImagen.Imagen = Convert.FromBase64String(imagen.Imagen);

                denunciaInstancia.DenunciaInstanciaImagenes.Add(denunciaInstanciaImagen);
            }
            record.DenunciaInstancia.Add(denunciaInstancia);

            await unitOfWork.Repository<Denuncia>().AddAsync(record);

            //Commit
            await unitOfWork.CommitAsync();

            var data = mapper.Map<DenunciaVm>(record);

            //data.DenunciaInstanciaImagenes = mapper.Map<List<DenunciaInstanciaImagenVm>>(request.DenunciaInstanciaImagenes);

            return data;
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.InnerException?.Message);
            throw;
        }


    }
}
