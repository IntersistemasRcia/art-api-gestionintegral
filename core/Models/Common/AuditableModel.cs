namespace core.Models.Common;

public class AuditableModel : BaseModel
{
    public DateTime CreatedAt { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public string? UpdatedBy { get; set; }

    public DateTime? DeletedAt { get; set; }

    public string? DeletedBy { get; set; }

    public string? DeletedObs { get; set; }

    public Guid GUID { get; set; } = Guid.NewGuid();
}
