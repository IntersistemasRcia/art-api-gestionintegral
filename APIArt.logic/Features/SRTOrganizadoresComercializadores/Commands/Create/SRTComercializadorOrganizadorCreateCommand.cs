using ArtApiGestionIntegral.core.Models.SRT;
using ArtApiGestionIntegral.core.Vms;
using MediatR;

namespace ArtApiGestionIntegral.logic.Features.SRTOrganizadoresComercializadores.Commands.Create;

public class SRTComercializadorOrganizadorCreateCommand : IRequest<SRTComercializadorOrganizadorVm>
{
    public int SRTComercializadorGOrganizadorInterno { get; set; }

    public string? Observaciones { get; set; }

    public long CUIL { get; set; }

    public string? Email { get; set; }

    public string? Telefono { get; set; }

    //public int ReferenteDatosInterno { get; set; }

    public string? RazonSocial { get; set; }

    public DateTime? FechaNacimiento { get; set; }

    public string? DomocilioCalle { get; set; }

    public string? DomicilioNumero { get; set; }

    public string? DomicilioPiso { get; set; }

    public string? DomicilioEntreCalle { get; set; }

    public string? DomicilioYCalle { get; set; }

    public string? CodLocalidad { get; set; }

    public int CodPostal { get; set; }
}
