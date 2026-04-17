using System;
using System.Collections.Generic;

namespace core.Models;

public partial class SsnfondoFiduciarioEnfermedadesProfesionale
{
    public int Interno { get; set; }

    public int? SsnpreConInterno { get; set; }

    public int? SsncoFfepInterno { get; set; }

    public decimal? ValorContable { get; set; }
}
