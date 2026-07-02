using System;
using System.Collections.Generic;

namespace core.Models.Denuncias;

public partial class DenunciaInstanciaReingreso
{
    public int Interno { get; set; }

    public int? DenInstInterno { get; set; }

    public DateTime? MotivoAltaFechaHora { get; set; }

    public string? MotivoIndicaciones { get; set; }

    public byte? MotivoAceptacion { get; set; }

    public string? MotivoDenegacion { get; set; }
}
