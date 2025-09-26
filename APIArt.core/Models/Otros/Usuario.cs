using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class Usuario
{
    public int UsuariosId { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Usuario1 { get; set; }

    public string Password { get; set; } = null!;

    public string? Email { get; set; }

    public int? Status { get; set; }

    public int? TotalCnt { get; set; }

    public int? SectorInterno { get; set; }
}
