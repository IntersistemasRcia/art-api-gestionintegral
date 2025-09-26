using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class Peseigeestablecimiento
{
    public int Interno { get; set; }

    public int? PesecaratulaInterno { get; set; }

    public int? Peseigeinterno { get; set; }

    public int? EstablecimientoEmpresaCodigo { get; set; }

    public int? TrabajadoresProduccion { get; set; }

    public int? TrabajadoresAdministrativos { get; set; }

    public int? TrabajadoresTerceros { get; set; }

    public int? At10diasMenos { get; set; }

    public int? At11diasMas { get; set; }

    public int? AtsecuelasIncapacitantes { get; set; }

    public int? Eptotal { get; set; }

    public int? CasosMortales { get; set; }
}
