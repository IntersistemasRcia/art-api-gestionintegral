using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class AuditoriaDetalle
{
    public int Interno { get; set; }

    public int? AuditoriaInterno { get; set; }

    public string? Campo { get; set; }

    public string? Valor { get; set; }

    public byte[]? Blob { get; set; }
}
