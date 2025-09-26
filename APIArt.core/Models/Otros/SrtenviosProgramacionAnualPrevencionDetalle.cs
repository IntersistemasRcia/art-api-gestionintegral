using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class SrtenviosProgramacionAnualPrevencionDetalle
{
    public int Interno { get; set; }

    public int? CabeceraInterno { get; set; }

    public int? ReferenciaInterno { get; set; }

    public byte? Formulario { get; set; }

    public short? Anio { get; set; }

    public byte? Periodo { get; set; }

    public string? Registro { get; set; }
}
