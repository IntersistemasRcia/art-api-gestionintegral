using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class SrtpublicacionesCiiuconversion
{
    public int Interno { get; set; }

    public int Rev4Ciiu6d { get; set; }

    public short Rev4Ciiu1d { get; set; }

    public string Rev4Descripcion { get; set; } = null!;

    public int Rev3Ciiu6d { get; set; }

    public short Rev3Ciiu1d { get; set; }

    public string Rev3Descripcion { get; set; } = null!;

    public int Rev2Ciiu6d { get; set; }

    public short Rev2Ciiu1d { get; set; }

    public string Rev2Descripcion { get; set; } = null!;
}
