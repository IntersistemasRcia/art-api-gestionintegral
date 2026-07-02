using System.ComponentModel.DataAnnotations;

namespace core.Models.Common;

public abstract class BaseModel
{
    [Key]
    public int Interno { get; set; }
}
