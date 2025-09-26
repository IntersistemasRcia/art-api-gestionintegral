using System.ComponentModel.DataAnnotations;

namespace APIArt.core.Models.Common;

public abstract class BaseModel
{
    [Key]
    public int Interno { get; set; }
}
