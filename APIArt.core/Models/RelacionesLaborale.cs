using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class RelacionesLaborale
{
    public int Interno { get; set; }

    public int? AfipArchivoInterno { get; set; }

    public int? AfiprelacionesLaboralesInterno { get; set; }

    public double? EmpleadorCuit { get; set; }

    public double? TrabajadorCuil { get; set; }

    public string? TrabajadorApellidoNombre { get; set; }

    public DateOnly? RelacionLaboralInicio { get; set; }

    public DateOnly? RelacionLaboralFin { get; set; }

    public string? ObraSocialCodigo { get; set; }

    public string? AltaClaveRegistro { get; set; }

    public DateTime? AltaClaveFechaHora { get; set; }

    public string? BajaClaveRegistro { get; set; }

    public DateTime? BajaClaveFechaHora { get; set; }

    public string? ModalidadContratoCodigo { get; set; }

    public bool? TrabajadorEsAgropecuario { get; set; }

    public string? AportesRegimen { get; set; }

    public string? SituacionBajaCodigo { get; set; }

    public DateTime? MovimientoFechaHora { get; set; }

    public string? MovimientoCodigo { get; set; }

    public double? RemuneracionBruta { get; set; }

    public byte? LiquidacionModalidadCodigo { get; set; }

    public int? ExplotacionSucursalCodigo { get; set; }

    public string? ActividadCodigo { get; set; }

    public string? PuestoDesempeniadoCodigo { get; set; }

    public DateOnly? RenunciaTelegramaFecha { get; set; }

    public string? RectificacionMarca { get; set; }

    public string? FormularioAgropecuarioNumero { get; set; }

    public string? ServicioTipo { get; set; }

    public string? CategoriaProfesionalCodigo { get; set; }

    public string? Cct { get; set; }

    public int? Periodo { get; set; }
}
