using core.Models.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace core.Models;

public partial class AfiliadoCuentaCorriente : BaseModel
{
    public int? IdArchivo { get; set; }

    public double CuitAportante { get; set; }

    public double? CuitContribuyente { get; set; }

    public int Periodo { get; set; }

    public int? ObligacionNumero { get; set; }

    public int? ObligacionSecuencia { get; set; }

    public int? Banco { get; set; }

    public int? Rectificativa { get; set; }

    public DateOnly? PresentacionFecha { get; set; }

    public int? ModalidadContratacion { get; set; }

    [StringLength(2)]
    public string? ZonaGeografica { get; set; }

    public int? ActividadDesempeñada { get; set; }

    public double? PorcentajeReduccion { get; set; }

    public double? RemuneracionTotal { get; set; }

    public double? RemuneracionR { get; set; }

    public double? PorcentajeTareasRiesgo { get; set; }

    public double? AporteObligatorioSegSoc { get; set; }

    public double? AporteVoluntarioSegSoc { get; set; }

    public int? Art { get; set; }

    public DateOnly? ProcesoFecha { get; set; }

    public int? CuilCondicion { get; set; }

    public double? RemImporte { get; set; }

    public int? SiniestroCodigo { get; set; }

    public int? Cuilsituacion { get; set; }

    public int? Situacion1 { get; set; }

    public int? Situacion1DiaDesde { get; set; }

    public int? Situacion2 { get; set; }

    public int? Situacion2DiaDesde { get; set; }

    public int? Situacion3 { get; set; }

    public int? Situacion3DiaDesde { get; set; }

    public double? Sueldo { get; set; }

    public double? Sac { get; set; }

    public double? HsExtras { get; set; }

    public double? ZonaDesfavorable { get; set; }

    public double? VacacionesAdelanto { get; set; }

    public int? DiasTrabajados { get; set; }

    public double? Adicionales { get; set; }

    public double? Premios { get; set; }

    public double? NoRemunerativo { get; set; }

    public int? Version { get; set; }

    public int? Release { get; set; }

    //public AfiliadoDato? AfiliadoDatos { get; set; }
}
