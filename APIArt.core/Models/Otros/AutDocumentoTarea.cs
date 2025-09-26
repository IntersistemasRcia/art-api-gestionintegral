using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class AutDocumentoTarea
{
    public int Interno { get; set; }

    public int? InternoDocumento { get; set; }

    public int? InternoTarea { get; set; }

    public byte? Vigente { get; set; }
}
