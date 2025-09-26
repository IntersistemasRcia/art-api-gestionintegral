using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class ViewConsultaCcmm
{
    public int CcmmcasInterno { get; set; }

    public double? DenSiniestroNro { get; set; }

    public int? CcmmcasMotivoCodigo { get; set; }

    public int? CcmmcasTipoCodigo { get; set; }

    public int? CcmmcasEstado { get; set; }

    public string? SiniestroTipo { get; set; }

    public DateTime? SiniestroFechaHora { get; set; }

    public double? DenAfiCuil { get; set; }

    public string? DenAfiNombre { get; set; }

    public double? DenEmpCuit { get; set; }

    public string? DenEmpRazonSocial { get; set; }

    public int? SrtpolNumero { get; set; }

    public DateOnly? CcmmcasTipValDanJunMediFecha { get; set; }

    public string? CcmmcasTipValDanJunMediAcuerdo { get; set; }

    public string? CcmmcasTipValDanJunMediLetrado { get; set; }

    public DateTime? CcmmcasTipValDanAudHomoFechaHora { get; set; }

    public double? CcmmcasTipValDanAudHomoMontoHomologado { get; set; }

    public DateOnly? CcmmcasTipValDanAcuHomoNotificacionFecha { get; set; }

    public DateOnly? CcmmcasTipValDanAcuHomoPagoFecha { get; set; }
}
