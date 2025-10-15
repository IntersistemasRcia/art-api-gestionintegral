using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace APIArt.core.Vms
{
    public class EstablecimientoUpdateVms
    {
        public double CUIT { get; set; }
        public int NroSucursal { get; set; }
        public string? Nombre { get; set; }
        public string? DomicilioCalle { get; set; }
        public string? DomicilioNro { get; set; }
        public int? Superficie { get; set; }
        public int? CantTrabajadores { get; set; }
        public string? EstadoAccion { get; set; }
        public int? EstadoFecha { get; set; }
        public string? EstadoSituacion { get; set; }
        public byte? BajaMotivo { get; set; }
        public int? Codigo { get; set; }
        public int? Numero { get; set; }
        public int? CodEstabEmpresa { get; set; }
        public int? CIIU { get; set; }
    }
}

