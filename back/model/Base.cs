using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

public abstract class BaseModel
{
    
    [Key]
    public Guid ObjectId {get; set;}
    public DateTime? CreatedDateTime {get;set;} 

    [MaxLength(64)]
    public string? CreatedBy {get; set;}

    
    [DefaultValue(false)]
    public bool IsDeleted {get; set;}
}