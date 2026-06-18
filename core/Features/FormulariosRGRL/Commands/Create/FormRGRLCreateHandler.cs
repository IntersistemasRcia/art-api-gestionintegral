using core.Contracts;
using core.Exceptions;
using core.Models;
using core.Models.FormulariosRGRL;
using core.Vms;
using core.Features.Formularios.Specs;
using core.Helpers;
using AutoMapper;
using MediatR;
using Dapper;

namespace core.Features.FormulariosRGRL.Commands.Create;

public class FormRGRLCreateHandler : IRequestHandler<FormRGRLCreateCommand, FormularioRGRLVm>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IMediator mediator;
    private readonly IMapper mapper;

    public FormRGRLCreateHandler(IMediator mediator, IUnitOfWork unitOfWork, IMapper mapper)
    {
        this.mediator = mediator;
        this.unitOfWork = unitOfWork;
        this.mapper = mapper;
    }

    public async Task<FormularioRGRLVm> Handle(FormRGRLCreateCommand request, CancellationToken cancellationToken)
    {
        if (request.CreacionFechaHora == null)
            request.CreacionFechaHora = DateTime.Today;

        var formularioRet = mapper.Map<RespuestaFormulario>(request);

        //BUsco el tipo de formulario para ver las respuestas
        var tipoFormulario = await unitOfWork.Repository<Formulario>().GetFirstOrDefaultAsync(new TiposFormulariosRGRLSpec(request.InternoFormulario));
        if (tipoFormulario == null)
            throw new BadRequestException("No existe Tipo Formulario");

        var establecimiento = await unitOfWork.Repository<RefEstablecimiento>().GetFirstOrDefaultAsync(request.InternoEstablecimiento);
        if (establecimiento == null)
            throw new BadRequestException("No existe Establecimiento");

        establecimiento.SRTLocalidad = await unitOfWork.SqlConnection.QueryFirstOrDefaultAsync<SRTLocalidad>("SELECT * FROM SRTLocalidad WHERE Interno = @Interno", new { Interno = establecimiento.SRTLocalidadInterno.Value });

        formularioRet.RefEstablecimiento = establecimiento;
        formularioRet.Formulario = tipoFormulario;        

        //RespuestasCuestionario
        formularioRet.RespuestasCuestionario = new List<RespuestaCuestionario>();
        foreach (var seccion in tipoFormulario.Secciones!)
        {
            foreach (var pregunta in seccion.Cuestionarios!)
            {
                var cuestionario = new RespuestaCuestionario()
                {
                    InternoCuestionario = pregunta.Interno,
                    InternoRespuestaFormulario = formularioRet.Interno,
                    Respuesta = "",
                    FechaRegularizacion = 0,
                    Observaciones = "",
                    EstadoAccion = "A",
                    EstadoFecha = DateTimeHelper.ConvertirFecha(DateTime.Today),
                    EstadoSituacion = "",
                    BajaMotivo = 0
                };
                formularioRet.RespuestasCuestionario.Add(cuestionario);
            }
        }

        //Contratistas
        formularioRet.RespuestasContratista = new List<RespuestaContratista>();
        for (int i = 0; i < tipoFormulario.CantidadContratistas; i++)
        {
            var contratista = new RespuestaContratista()
            {
                InternoRespuestaFormulario = formularioRet.Interno,
                CUIT = 0,
                Contratista = "",
                EstadoAccion = "A",
                EstadoFecha = DateTimeHelper.ConvertirFecha(DateTime.Today),
                EstadoSituacion = "",
                BajaMotivo = 0,
                Renglon = i
            };
            formularioRet.RespuestasContratista.Add(contratista);
        }

        //Gremios
        formularioRet.RespuestasGremio = new List<RespuestaGremio>();
        for (int i = 0; i < tipoFormulario.CantidadGremios; i++)
        {
            var gremio = new RespuestaGremio()
            {
                InternoRespuestaFormulario = formularioRet.Interno,
                Legajo = 0,
                Nombre = "",
                EstadoAccion = "A",
                EstadoFecha = DateTimeHelper.ConvertirFecha(DateTime.Today),
                EstadoSituacion = "",
                BajaMotivo = 0,
                Renglon = i
            };
            formularioRet.RespuestasGremio.Add(gremio);
        }

        //Responsables
        formularioRet.RespuestasResponsable = new List<RespuestaResponsable>();
        for (int i = 0; i < tipoFormulario.CantidadResponsables; i++)
        {
            var responsable = new RespuestaResponsable()
            {
                InternoRespuestaFormulario = formularioRet.Interno,
                CUIT = 0,
                Responsable = "",
                Cargo = "R",
                Representacion = 0,
                EsContratado = 0,
                TituloHabilitante = "",
                Matricula = "",
                EntidadOtorganteTitulo = "",
                EstadoAccion = "A",
                EstadoFecha = DateTimeHelper.ConvertirFecha(DateTime.Today),
                EstadoSituacion = "",
                BajaMotivo = 0,
                Renglon = i
            };
            formularioRet.RespuestasResponsable.Add(responsable);
        }

        await unitOfWork.Repository<RespuestaFormulario>().AddAsync(formularioRet);

        await unitOfWork.CommitAsync();

        return mapper.Map<FormularioRGRLVm>(formularioRet);
    }
}
