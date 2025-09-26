using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class SsnenvioEstadoFlujoEfectivo
{
    public int Interno { get; set; }

    public int? SsnenvPreConInterno { get; set; }

    public int? SsnesFlEfInterno { get; set; }

    public int? SsnpreConInterno { get; set; }

    public decimal? IniEjer { get; set; }

    public decimal? ModifSaldosEjerAnt { get; set; }

    public decimal? CierreEjer { get; set; }

    public decimal? GanOrdEjer { get; set; }

    public decimal? ImpGanDevEjer { get; set; }

    public decimal? VarPrevPremAcobrar { get; set; }

    public decimal? VarPrevCoaseg { get; set; }

    public decimal? DepreInmYbienesMueblesUso { get; set; }

    public decimal? DepreOtrosAct { get; set; }

    public decimal? ResInvValorPatProp { get; set; }

    public decimal? VarPrevPasivo { get; set; }

    public decimal? VarPrevInm { get; set; }

    public decimal? VarRevInm { get; set; }

    public decimal? VarCredAsegPeriodo { get; set; }

    public decimal? VarSalReasegCoasegPeriodo { get; set; }

    public decimal? VarOtrCred { get; set; }

    public decimal? VarDeudasAseg { get; set; }

    public decimal? VarDeudasReasegCoasegPeriodo { get; set; }

    public decimal? VarDeudasInterSeg { get; set; }

    public decimal? VarOtrasDeudas { get; set; }

    public decimal? VarComprTec { get; set; }

    public decimal? VarInvNetoResFinan { get; set; }

    public decimal? ImpGanPagadoPeriodo { get; set; }

    public decimal? GananciaExtraEjer { get; set; }

    public decimal? InmBienesMueblesUsoCobrosPagosNetos { get; set; }

    public decimal? OtrosActCobrosPagosNetos { get; set; }

    public decimal? CobrosDivSocPart { get; set; }

    public decimal? AportCapSocPart { get; set; }

    public decimal? AportCapRecAcc { get; set; }

    public decimal? DivPagadosAcc { get; set; }
}
