using APIArt.core.Models.Common;

namespace APIArt.core.Models.Denuncias;

public partial class DenunciaInstancia : BaseModel
{
    public int Denuncia { get; set; }

    public DateTime? FechaHora { get; set; }

    public string? TipoInstancia { get; set; }

    public string? Comentario { get; set; }

    public byte[]? Formulario { get; set; }

    public string? AutorizacionEstado { get; set; }

    public int? OperadorInterno { get; set; }

    public DateTime? ProximoControlMedicoFechaHora { get; set; }

    public DateTime? TrasladoFechaHora { get; set; }

    public byte? TrasladoConRetorno { get; set; }

    public byte? TrasladoConEspera { get; set; }

    public byte? TrasladoMismaDireccion { get; set; }

    public double? TrasladoDistanciaEstimadaKms { get; set; }

    public string? TrasladoTipo { get; set; }

    public double? TrasladoPrestadorCuit { get; set; }

    public string? TrasladoIdaDesdeDirCalle { get; set; }

    public string? TrasladoIdaDesdeDirNro { get; set; }

    public string? TrasladoIdaDesdeDirBarrio { get; set; }

    public string? TrasladoIdaDesdeDirEntreCalle1 { get; set; }

    public string? TrasladoIdaDesdeDirEntreCalle2 { get; set; }

    public string? TrasladoIdaHastaDirCalle { get; set; }

    public string? TrasladoIdaHastaDirNro { get; set; }

    public string? TrasladoIdaHastaDirBarrio { get; set; }

    public string? TrasladoIdaHastaDirEntreCalle1 { get; set; }

    public string? TrasladoIdaHastaDirEntreCalle2 { get; set; }

    public double? TrasladoIdaDistanciaEstimadaKms { get; set; }

    public string? TrasladoVueltaDesdeDirCalle { get; set; }

    public string? TrasladoVueltaDesdeDirNro { get; set; }

    public string? TrasladoVueltaDesdeDirBarrio { get; set; }

    public string? TrasladoVueltaDesdeDirEntreCalle1 { get; set; }

    public string? TrasladoVueltaDesdeDirEntreCalle2 { get; set; }

    public string? TrasladoVueltaHastaDirCalle { get; set; }

    public string? TrasladoVueltaHastaDirNro { get; set; }

    public string? TrasladoVueltaHastaDirBarrio { get; set; }

    public string? TrasladoVueltaHastaDirEntreCalle1 { get; set; }

    public string? TrasladoVueltaHastaDirEntreCalle2 { get; set; }

    public double? TrasladoVueltaDistanciaEstimadaKms { get; set; }

    public List<DenunciaInstanciaImagen>? DenunciaInstanciaImagenes { get; set; }
}
