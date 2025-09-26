using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class UsuariosWeb
{
    public int UsuariosWebId { get; set; }

    public long? Cuit { get; set; }

    public string? Usuario { get; set; }

    public string? Password { get; set; }

    public string? Nombre { get; set; }

    public string? Tipo { get; set; }

    public string? EMail { get; set; }
}
