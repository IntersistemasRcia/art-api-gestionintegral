using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class AutDocumentoSector
{
    public int Interno { get; set; }

    public int? InternoDocumento { get; set; }

    public int? InternoSector { get; set; }

    public byte? Vigente { get; set; }
}
