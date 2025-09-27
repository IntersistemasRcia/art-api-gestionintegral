using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class VAvisoObraUltimoConfirmado
{
    public int Interno { get; set; }

    public double EmpleadorCuit { get; set; }

    public string EmpleadorRazonSocial { get; set; } = null!;

    public string? ObraTipo { get; set; }

    public short? ObraNumero { get; set; }

    public int? ObraSecuencia { get; set; }

    public string? DireccionCalleRuta { get; set; }

    public string? DireccionNumero { get; set; }

    public string? DireccionLocalidad { get; set; }

    public string? DireccionDeptoPartido { get; set; }

    public byte? DireccionPciaCodigo { get; set; }

    public string? DireccionCpa { get; set; }

    public DateOnly? RecepcionFecha { get; set; }

    public DateOnly? ActividadInicioFecha { get; set; }

    public int? Superficie { get; set; }

    public byte? Plantas { get; set; }

    public string? IngCivCaminos { get; set; }

    public string? IngCivCalles { get; set; }

    public string? IngCivAutopistas { get; set; }

    public string? IngCivPuentes { get; set; }

    public string? IngCivTuneles { get; set; }

    public string? IngCivObrFerroviarias { get; set; }

    public string? IngCivObrHidraulicas { get; set; }

    public string? IngCivAlcantarillas { get; set; }

    public string? IngCivPuertos { get; set; }

    public string? IngCivAeropuertos { get; set; }

    public string? IngCivOtros { get; set; }

    public string? MonIndDestileria { get; set; }

    public string? MonIndGenElectrica { get; set; }

    public string? MonIndMineria { get; set; }

    public string? MonIndManufUrbana { get; set; }

    public string? MonIndOtros { get; set; }

    public string? DuctosTuberias { get; set; }

    public string? DuctosEstaciones { get; set; }

    public string? DuctosOtros { get; set; }

    public string? RedesTransElectAv { get; set; }

    public string? RedesTransElectBv { get; set; }

    public string? RedesComunicaciones { get; set; }

    public string? RedesOtros { get; set; }

    public string? OtrasConstExcavaciones { get; set; }

    public string? OtrasConstInstHidrGas { get; set; }

    public string? OtrasConstInstElectro { get; set; }

    public string? OtrasConstInstAireAcon { get; set; }

    public string? OtrasConstReparaciones { get; set; }

    public string? OtrasConstOtros { get; set; }

    public string? ArqViviendas { get; set; }

    public string? ArqEdifPisosMultiples { get; set; }

    public string? ArqUrbanizacion { get; set; }

    public string? ArqEdifComerciales { get; set; }

    public string? ArqEdifOficinas { get; set; }

    public string? ArqEscuelas { get; set; }

    public string? ArqHospitales { get; set; }

    public string? ArqOtros { get; set; }

    public string? ActExcavacion { get; set; }

    public string? ActDemolicion { get; set; }

    public string? ActAlbanileria { get; set; }

    public string? ActHa { get; set; }

    public string? ActMontajesElectro { get; set; }

    public string? ActInstalaciones { get; set; }

    public string? ActEstructMetalicas { get; set; }

    public string? ActElectricidad { get; set; }

    public string? ActAscensores { get; set; }

    public string? ActPintura { get; set; }

    public string? ActMayorMilSupCubierta { get; set; }

    public string? ActSilletas { get; set; }

    public string? ActMediosIzaje { get; set; }

    public string? ActAltaMediaTension { get; set; }

    public string? ActOtros { get; set; }

    public DateOnly? ActividadFinFecha { get; set; }

    public DateOnly? SuspensionFecha { get; set; }

    public DateOnly? ReinicioFecha { get; set; }

    public string? OperacionTipo { get; set; }

    public DateOnly? ExcavacionInicioFecha { get; set; }

    public DateOnly? ExcavacionFinFecha { get; set; }

    public DateOnly? DemolicionInicioFecha { get; set; }

    public DateOnly? DemolicionFinFecha { get; set; }

    public string? Observaciones { get; set; }

    public DateOnly? ConfirmacionFecha { get; set; }

    public string? ObraTipo1 { get; set; }

    public string? OperacionTipo1 { get; set; }
}
