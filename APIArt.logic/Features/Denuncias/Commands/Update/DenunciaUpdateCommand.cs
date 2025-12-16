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

    public DateTime FechaHoraSiniestro { get; set; }

    public string? EnViaPublica { get; set; }

    public string? Roam { get; set; }

    public int RoamNumero { get; set; }

    public int RoamInterno { get; set; }

    public int RoamAnio { get; set; }

    public string? TipoAccidente { get; set; }

    public string? EstadoDenunciaSiniestro { get; set; }

    //DenunciaContectoInicial
    public string? Telefono { get; set; }

    public string? ApellidoNombres { get; set; }

    public string? RelacionConFamiliar { get; set; }

    public string? TipoDenuncia { get; set; }

    public string? TipoSiniestro { get; set; }


    //DenunciaEstadoTrabajador
    public string? EstaConsciente { get; set; }

    public string? Color { get; set; }

    public string? Habla { get; set; }

    public string? Gravedad { get; set; }

    public string? Respira { get; set; }

    public string? Observaciones { get; set; }

    public string? TieneHemorragia { get; set; }

    public string? ContextoDenuncia { get; set; }
}
