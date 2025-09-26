using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class SsnenvioFondoFiduciarioEnfermedadesProfesionale
{
    public int Interno { get; set; }

    public int? SsnenvPreConInterno { get; set; }

    public string? Codigo { get; set; }

    public int? SsnffepInterno { get; set; }

    public int? SsnpreConInterno { get; set; }

    public int? SsncoFfepInterno { get; set; }

    public decimal? ValorContable { get; set; }
}
