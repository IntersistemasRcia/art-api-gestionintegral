using APIArt.core.Models;
using ArtApiGestionIntegral.core.Vms;
using MediatR;

namespace ArtApiGestionIntegral.logic.Features.SRTComercializadores.Commands.Update;

public class SRTComercializadorUpdateCommand : IRequest<SRTComercializadorVm>
{
    public int Interno { get; set; }

    public double? Cuil { get; set; }

    public string? Matricula { get; set; }

    public string? Email { get; set; }

    public string? Telefono { get; set; }

    public string? Movil { get; set; }

    //public int? ReferenteDatosInterno { get; set; }

    public string? CanalInterviniente { get; set; }

    public DateOnly? InicioFecha { get; set; }

    public DateOnly? BajaFecha { get; set; }

    public double? Comision { get; set; }

    public byte? AplicaIva { get; set; }

    public double? ServiciosAdicionales { get; set; }

    public int SRTComercializadorOrganizadorInterno { get; set; }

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
