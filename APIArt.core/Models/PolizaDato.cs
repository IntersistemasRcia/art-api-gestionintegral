using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class PolizaDato
{
    public int Interno { get; set; }

    public int? GestionNumero { get; set; }

    public int? PolizaInterno { get; set; }

    public int? Endoso { get; set; }

    public int? FechaEndoso { get; set; }

    public int? FechaInicio { get; set; }

    public int? FechaFinal { get; set; }

    public double? Ciiu { get; set; }

    public string? NivelCumplimiento { get; set; }

    public int? CantidadTrabajadores { get; set; }

    public double? MasaSalarial { get; set; }

    public double? Alicuota { get; set; }

    public double? FondoFiduciario { get; set; }

    public double? CuotaInicial { get; set; }

    public string? EmpleadorIlt { get; set; }

    public string? EsPrestador { get; set; }

    public int? CantidadEstablecimientos { get; set; }

    public double? Bonificaciones { get; set; }

    public string? ClausulaPenal { get; set; }

    public int? FechaSuscripcion { get; set; }

    public int? FechaSuscripcionEmpleador { get; set; }

    public double? FirmanteCuit { get; set; }

    public string? FirmanteRazonSocial { get; set; }

    public double? OrganizadorCuit { get; set; }

    public string? OrganizadorRazonSocial { get; set; }

    public double? PromotorCuit { get; set; }

    public string? PromotorRazonSocial { get; set; }

    public double? FirmanteCuil { get; set; }

    public string? FirmanteNombre { get; set; }

    public string? Spdestado { get; set; }
}
