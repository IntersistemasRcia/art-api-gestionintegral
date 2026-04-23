using System;
using System.Collections.Generic;

namespace core.Models;

public partial class SrtcuitesAsociado
{
    public int Interno { get; set; }

    public double Cuit { get; set; }

    public double CuitAnterior { get; set; }

    public string FechaNovedad { get; set; } = null!;
}
