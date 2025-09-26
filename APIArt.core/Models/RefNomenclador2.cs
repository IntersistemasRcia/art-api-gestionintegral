using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class RefNomenclador2
{
    public int Interno { get; set; }

    public int Codigo { get; set; }

    public string? Descripcion { get; set; }

    public double? Medico { get; set; }

    public double? Ayudante1 { get; set; }

    public double? Ayudante2 { get; set; }

    public double? Anestesista { get; set; }

    public double? Gastos { get; set; }

    public string? TipoHonorarios { get; set; }

    public string? TipoGastos { get; set; }

    public int? BajaFecha { get; set; }
}
