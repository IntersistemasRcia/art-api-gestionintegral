namespace core.Models.ARTAuth;

public class Usuario
{
    public string? Id { get; set; }

    public Int64 CUIT { get; set; }

    public string? Nombre { get; set; }

    public string? Tipo { get; set; }

    public int? SectorId { get; set; }

    public string? Titulo { get; set; }

    public string? Matricula { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? LastModifiedDate { get; set; }

    public string? LastModifiedBy { get; set; }

    public DateTime? DeletedDate { get; set; }

    public string? DeletedBy { get; set; }

    public string? DeletedObs { get; set; }
    
    public int CargoId { get; set; }
}
