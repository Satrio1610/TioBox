using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

public abstract class BaseModel
{
    
    [Key,MaxLength(64)]
    public string ObjectId {get; set;}= null!; 
    public DateTime? CreatedDateTime {get;set;} 

    [MaxLength(64)]
    public string? CreatedBy {get; set;}

    
    [DefaultValue(false)]
    public bool IsDeleted {get; set;}
}