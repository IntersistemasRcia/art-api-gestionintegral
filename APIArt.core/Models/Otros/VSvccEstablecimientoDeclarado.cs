using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class VSvccEstablecimientoDeclarado
{
    public int Interno { get; set; }

    public double? EmpleadorCuit { get; set; }

    public int? IdEstablecimientoDeclarado { get; set; }

    public int? IdEstablecimientoEmpresa { get; set; }

    public string? DescripcionActividad { get; set; }

    public int? CantTrabEventualesProd { get; set; }

    public int? CantTrabEventualesAdmin { get; set; }

    public int? CantTrabPropiosProd { get; set; }

    public int? CantTrabPropiosAdmin { get; set; }

    public string? Mail { get; set; }

    public string? Telefono { get; set; }

    public double? CuilContacto { get; set; }

    public byte? PermitidoFumar { get; set; }

    public byte? LugaresCerradosParaFumar { get; set; }

    public int? PresentacionInterno { get; set; }

    public string? RefEstDescripcion { get; set; }
}
