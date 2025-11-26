using APIArt.core.Vms;
using MediatR;

namespace APIArt.logic.Features.Denuncias.Commands.Create;

public class DenunciaCreateCommand : IRequest<DenunciaVm>
{
    // Paso 1: Datos Iniciales - Contacto Inicial
    public string? Telefonos { get; set; }
    public string? ApellidoNombres { get; set; }
    public string? RelacionAccidentado { get; set; }

    // Información del Siniestro
    public TipoDenuncia TipoDenuncia { get; set; } = TipoDenuncia.Unknown;
    public string? TipoSiniestro { get; set; }
    public SiNoUnknown EnViaPublica { get; set; } = SiNoUnknown.Unknown;

    // Accidente de Trabajo
    public string? FechaOcurrencia { get; set; }
    public string? Hora { get; set; }
    public string? Calle { get; set; }
    public string? Nro { get; set; }
    public string? Piso { get; set; }
    public string? Dpto { get; set; }
    public string? EntreCalle { get; set; }
    public string? EntreCalleY { get; set; }
    public string? Descripcion { get; set; }
    public string? CodLocalidad { get; set; }
    public string? CodPostal { get; set; }

    // Paso 2: Datos del Trabajador
    public string? Cuil { get; set; }
    public string? DocTipo { get; set; }
    public string? DocNumero { get; set; }
    public string? Nombre { get; set; }
    public string? FechaNac { get; set; }
    public string? Sexo { get; set; }
    public string? EstadoCivil { get; set; }
    public string? Nacionalidad { get; set; }
    public string? ObraSocial { get; set; }
    public string? DomicilioCalle { get; set; }
    public string? DomicilioNro { get; set; }
    public string? DomicilioPiso { get; set; }
    public string? DomicilioDpto { get; set; }
    public string? Telefono { get; set; }
    public string? Email { get; set; }
    public string? Localidad { get; set; }
    public string? CodPostalTrabajador { get; set; }

    // Paso 3: Datos del Siniestro (Estado del Trabajador)
    public IgnoraSiNo EstaConsciente { get; set; } = IgnoraSiNo.Ignora;
    public string? Color { get; set; }
    public IgnoraSiNo Habla { get; set; } = IgnoraSiNo.Ignora;
    public GravedadEstado Gravedad { get; set; } = GravedadEstado.Ignora;
    public IgnoraSiNo Respira { get; set; } = IgnoraSiNo.Ignora;
    public string? Observaciones { get; set; }
    public IgnoraSiNo TieneHemorragia { get; set; } = IgnoraSiNo.Ignora;
    public ContextoDenuncia ContextoDenuncia { get; set; } = ContextoDenuncia.Ignora;

    // ROAM
    public RoamOption Roam { get; set; } = RoamOption.Unknown;
    public string? RoamNro { get; set; }
    public string? RoamAno { get; set; }
    public string? RoamCodigo { get; set; }

    // Tipo de Traslado
    public string? TipoTraslado { get; set; }
    public string? PrestadorTraslado { get; set; }

    // Prestador Inicial
    public string? PrestadorInicialCuit { get; set; }
    public string? PrestadorInicialRazonSocial { get; set; }

    // Verificación de Contacto Inicial
    public string? VerificaContactoInicial { get; set; }

    // Paso 4: Confirmación
    // Archivos adjuntos
    //public List<IFormFile>? ArchivosAdjuntos { get; set; }
    
}

public enum TipoDenuncia
{
    Unknown = 0,
    AccidenteTrabajo = 1,
    Enfermedad = 2
}

public enum SiNoUnknown
{
    Unknown = 0,
    Si = 1,
    No = 2
}

public enum IgnoraSiNo
{
    Ignora = 0,
    Si = 1,
    No = 2
}

public enum GravedadEstado
{
    Ignora = 0,
    Leve = 1,
    Grave = 2,
    Critico = 3
}

public enum ContextoDenuncia
{
    Ignora = 0,
    Urgente = 1,
    Normal = 2
}

public enum RoamOption
{
    Unknown = 0,
    No = 1,
    Si = 2
}