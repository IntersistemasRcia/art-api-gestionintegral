using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class DemandasJudicialesActuacionesJudiciale
{
    public int Interno { get; set; }

    public int? DemandasJudicialesInterno { get; set; }

    public string? ExpedienteNro { get; set; }

    public string? Caratula { get; set; }

    public DateOnly? NotificacionFecha { get; set; }

    public string? DepartamentoJudicial { get; set; }

    public double? Cuit { get; set; }

    public double? Cuil { get; set; }

    public string? SecloNumeroMediacionPrevia { get; set; }

    public string? LitigioTrazadorNumero { get; set; }

    public string? MontoReclamadoIndeterminado { get; set; }

    public double? MontoReclamado { get; set; }

    public double? IncapacidadPorcentajeReclamado { get; set; }

    public string? EstudiosMedicos { get; set; }

    public string? CertificadosMedicos { get; set; }

    public string? ExamenFisicoArt { get; set; }

    public string? VinculoLaboral { get; set; }

    public string? ActuacionArt { get; set; }

    public string? ContingenciaReclamada1 { get; set; }

    public string? ContingenciaReclamada2 { get; set; }

    public string? ContingenciaReclamada3 { get; set; }

    public string? EnfermedadReclamada1 { get; set; }

    public string? EnfermedadReclamada2 { get; set; }

    public string? EnfermedadReclamada3 { get; set; }

    public string? ObjetoReclamo1 { get; set; }

    public string? ObjetoReclamo2 { get; set; }

    public string? ObjetoReclamo3 { get; set; }

    public double? IncapacidadPorcentajePerito { get; set; }

    public string? InstanciaPrimeraSentencia { get; set; }

    public DateOnly? InstanciaPrimeraSentenciaFecha { get; set; }

    public double? InstanciaPrimeraMonto { get; set; }

    public double? InstanciaPrimeraIncapacidadPorcentaje { get; set; }

    public string? InstanciaPrimeraAjustaBaremo { get; set; }

    public string? InstanciaSegundaSentencia { get; set; }

    public DateOnly? InstanciaSegundaSentenciaFecha { get; set; }

    public double? InstanciaSegundaMonto { get; set; }

    public double? InstanciaSegundaIncapacidadPorcentaje { get; set; }

    public string? InstanciaSegundaAjustaBaremo { get; set; }

    public string? CorteProvincialSentencia { get; set; }

    public DateOnly? CorteProvincialSentenciaFecha { get; set; }

    public double? CorteProvincialMonto { get; set; }

    public double? CorteProvincialIncapacidadPorcentaje { get; set; }

    public string? CorteProvincialAjustaBaremo { get; set; }

    public string? CorteSupremaSentencia { get; set; }

    public DateOnly? CorteSupremaSentenciaFecha { get; set; }

    public double? CorteSupremaMonto { get; set; }

    public double? CorteSupremaIncapacidadPorcentaje { get; set; }

    public string? CorteSupremaAjustaBaremo { get; set; }

    public string? DenunciaPenal { get; set; }

    public string? DenunciaPenalExpedienteNumero { get; set; }

    public string? DenunciaPenalDepartamentoJudicial { get; set; }

    public string? OperacionTipo { get; set; }

    public byte? CaracterArt { get; set; }

    public DateTime? IngresoFechaHora { get; set; }

    public DateTime? UltimaModificacionFechaHora { get; set; }
}
