namespace core.Models.ARTAuth;

public class UsuarioEmpresa
{
    public int Id { get; set; }

    public string? UsuarioId { get; set; }

    public int EmpresaId { get; set; }

    public DateTime? FechaBaja { get; set; }

    public DateTime? DeletedDate { get; set; }
}
