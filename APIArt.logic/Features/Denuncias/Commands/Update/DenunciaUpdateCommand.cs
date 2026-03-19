using APIArt.core.Vms;
using MediatR;
using System.Text.Json.Serialization;

namespace ArtApiGestionIntegral.logic.Features.Denuncias.Commands.Update;

public class DenunciaUpdateCommand : IRequest<DenunciaVm>
{
    [JsonIgnore]
    public int Interno { get; set; }

    public int DenunciaNro { get; set; }

    public double? SiniestroNro { get; set; }

    public string? SiniestroTipo { get; set; }

    public double? EmpCuit { get; set; }

    public double? EmpPoliza { get; set; }

    public string? EmpRazonSocial { get; set; }

    public int? EmpCiiu { get; set; }

    public string? EmpDomicilioCalle { get; set; }

    public string? EmpDomicilioNro { get; set; }

    public string? EmpDomicilioPiso { get; set; }

    public string? EmpDomicilioDpto { get; set; }

    public string? EmpDomicilioEntreCalle1 { get; set; }

    public string? EmpDomicilioEntreCalle2 { get; set; }

    public string? EmpCodLocalidad { get; set; }

    public int? EmpCodPostal { get; set; }

    public string? EmpTelefonos { get; set; }

    public string? EmpeMail { get; set; }

    public double? EmpOcCuit { get; set; }

    public string? EmpOcRazonSocial { get; set; }

    public string? EmpOcEstablecimiento { get; set; }

    public int? EmpOcCiiu { get; set; }

    public string? EmpOcDomicilioCalle { get; set; }

    public string? EmpOcDomicilioNro { get; set; }

    public string? EmpOcDomicilioPiso { get; set; }

    public string? EmpOcDomicilioDpto { get; set; }

    public string? EmpOcDomicilioEntreCalle1 { get; set; }

    public string? EmpOcDomicilioEntreCalle2 { get; set; }

    public string? EmpOcCodLocalidad { get; set; }

    public int? EmpOcCodPostal { get; set; }

    public string? EmpOcSubContrato { get; set; }

    public string? EmpOcTelefonos { get; set; }

    public string? EmpOceMail { get; set; }

    public double? EmpEstCuit { get; set; }

    public string? EmpEstRazonSocial { get; set; }

    public string? EmpEstEstablecimiento { get; set; }

    public int? EmpEstCiiu { get; set; }

    public string? EmpEstDomicilioCalle { get; set; }

    public string? EmpEstDomicilioNro { get; set; }

    public string? EmpEstDomicilioPiso { get; set; }

    public string? EmpEstDomicilioDpto { get; set; }

    public string? EmpEstDomicilioEntreCalle1 { get; set; }

    public string? EmpEstDomicilioEntreCalle2 { get; set; }

    public string? EmpEstCodLocalidad { get; set; }

    public int? EmpEstCodPostal { get; set; }

    public string? EmpEstTelefonos { get; set; }

    public string? EmpEsteMail { get; set; }

    public double? PrestadorCuit { get; set; }

    public double? AfiCuil { get; set; }

    public string? AfiDocTipo { get; set; }

    public double? AfiDocNumero { get; set; }

    public string? AfiNombre { get; set; }

    public int? AfiFechaNacimiento { get; set; }

    public string? AfiSexo { get; set; }

    public string? AfiEstadoCivil { get; set; }

    public int? AfiNacionalidad { get; set; }

    public string? AfiDomicilioCalle { get; set; }

    public string? AfiDomicilioNro { get; set; }

    public string? AfiDomicilioPiso { get; set; }

    public string? AfiDomicilioDpto { get; set; }

    public string? AfiDomicilioEntreCalle1 { get; set; }

    public string? AfiDomicilioEntreCalle2 { get; set; }

    public string? AfiCodLocalidad { get; set; }

    public int? AfiCodPostal { get; set; }

    public string? AfieMail { get; set; }

    public string? AfiTelefono { get; set; }

    public string? AfiObraSocial { get; set; }

    public string? Comentario { get; set; }

    public string? OrigenIngreso { get; set; }

    public string? TrasladoTipo { get; set; }

    public byte? AvisoTrabajadorFueraNomina { get; set; }

    public bool? AvisoEmpleadorSinContratoVigente { get; set; }

    public int DenunciaCanalIngresoInterno { get; set; }

    //DenunciaSiniestro
    public string? Descripcion { get; set; }

    public DateTime? FechaHoraSiniestro { get; set; }

    public DateTime? FechaHoraTomaConocimientoSiniestro { get; set; }

    public string? EnViaPublica { get; set; }

    public string? Roam { get; set; }

    public int RoamNumero { get; set; }

    public int RoamInterno { get; set; }

    public int RoamAnio { get; set; }

    public string? TipoAccidente { get; set; }

    public string? EstadoDenunciaSiniestro { get; set; }

    //DenunciaContactoInicial
    public string? ConIniTelefono { get; set; }

    public string? ConIniApellidoNombres { get; set; }

    public string? ConIniRelacionConFamiliar { get; set; }

    public string? ConIniTipoDenuncia { get; set; }

    public string? ConIniTipoSiniestro { get; set; }

    public int ConIniCodLocalidad { get; set; }

    public string? ConIniCodPostal { get; set; }

    public string? ConIniLocalidad { get; set; }

    public string? ConIniDomicilioCalle { get; set; }

    public string? ConIniDomicilioNumero { get; set; }

    public string? ConIniDomicilioPiso { get; set; }

    public string? ConIniDomicilioDepartamento { get; set; }

    public string? ConIniDomicilioEntreCalle { get; set; }

    public string? ConIniDomicilioYCalle { get; set; }


    //DenunciaEstadoTrabajador
    public string? EstTrabEstaConsciente { get; set; }

    public string? EstTrabColor { get; set; }

    public string? EstTrabHabla { get; set; }

    public string? EstTrabGravedad { get; set; }

    public string? EstTrabRespira { get; set; }

    public string? EstTrabObservaciones { get; set; }

    public string? EstTrabTieneHemorragia { get; set; }

    public string? EstTrabContextoDenuncia { get; set; }

    public string? EstTrabVerificaContactoInicial { get; set; }

    public string? EstTrabPrestadorTraslado { get; set; }

    public List<DenunciaInstanciaImagenUpdateCommand>? DenunciaInstanciaImagenes { get; set; }
}


public class DenunciaInstanciaImagenUpdateCommand
{
    public int Interno { get; set; }

    public int? InternoRefDenImgTipo { get; set; } = 0;

    public string? TipoDocumentacion { get; set; }

    public string? ArchivoNombre { get; set; }

    public string? Imagen { get; set; }
}
