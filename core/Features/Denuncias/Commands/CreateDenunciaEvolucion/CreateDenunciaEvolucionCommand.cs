using ArtApiGestionIntegral.core.Vms;
using MediatR;
using System.Text.Json.Serialization;

namespace core.Features.Denuncias.Commands.CreateDenunciaEvolucion;

public class CreateDenunciaEvolucionCommand : IRequest<DenunciaInstanciaVm>
{
    [JsonIgnore]
    public int Denuncia { get; set; }

    public DateTime FechaHora { get; set; }

    public string TipoInstancia { get; set; } = string.Empty;

    public string Comentario { get; set; } = string.Empty;

    public string AutorizacionEstado { get; set; } = string.Empty;

    public DateTime ProximoControlMedicoFechaHora { get; set; }

    public DateTime TrasladoFechaHora { get; set; }

    public int TrasladoConRetorno { get; set; }
    public int TrasladoConEspera { get; set; }
    public int TrasladoMismaDireccion { get; set; }
    public int TrasladoDistanciaEstimadaKms { get; set; }
    public string TrasladoTipo { get; set; } = string.Empty;
    public long TrasladoPrestadorCUIT { get; set; }
    public string TrasladoIdaDesdeDirCalle { get; set; } = string.Empty;
    public string TrasladoIdaDesdeDirNro { get; set; } = string.Empty;
    public string TrasladoIdaDesdeDirBarrio { get; set; } = string.Empty;
    public string TrasladoIdaDesdeDirEntreCalle1 { get; set; } = string.Empty;
    public string TrasladoIdaDesdeDirEntreCalle2 { get; set; } = string.Empty;
    public string TrasladoIdaHastaDirCalle { get; set; } = string.Empty;
    public string TrasladoIdaHastaDirNro { get; set; } = string.Empty;
    public string TrasladoIdaHastaDirBarrio { get; set; } = string.Empty;
    public string TrasladoIdaHastaDirEntreCalle1 { get; set; } = string.Empty;
    public string TrasladoIdaHastaDirEntreCalle2 { get; set; } = string.Empty;
    public int TrasladoIdaDistanciaEstimadaKms { get; set; }
    public string TrasladoVueltaDesdeDirCalle { get; set; } = string.Empty;
    public string TrasladoVueltaDesdeDirNro { get; set; } = string.Empty;
    public string TrasladoVueltaDesdeDirBarrio { get; set; } = string.Empty;
    public string TrasladoVueltaDesdeDirEntreCalle1 { get; set; } = string.Empty;
    public string TrasladoVueltaDesdeDirEntreCalle2 { get; set; } = string.Empty;
    public string TrasladoVueltaHastaDirCalle { get; set; } = string.Empty;
    public string TrasladoVueltaHastaDirNro { get; set; } = string.Empty;
    public string TrasladoVueltaHastaDirBarrio { get; set; } = string.Empty;
    public string TrasladoVueltaHastaDirEntreCalle1 { get; set; } = string.Empty;
    public string TrasladoVueltaHastaDirEntreCalle2 { get; set; } = string.Empty;
    public int TrasladoVueltaDistanciaEstimadaKms { get; set; }
}
