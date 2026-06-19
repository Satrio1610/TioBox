using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;

public abstract class BaseModel
{
    
    [Key]
    public Guid? ObjectId {get; set;}

    /// <summary>
    /// Human Readable identifier for record
    /// When referencing id in api url, use this 
    /// </summary>
    public String? ClientID {get; set;}

    public DateTime? CreatedDateTime {get;set;} 

    public Guid? CreatedBy {get; set;}

    public DateTime? ModifiedDateTime {get;set;} 

    public Guid? ModifiedBy {get; set;}
    
    [DefaultValue(false)]
    public bool? IsDeleted {get; set;}

    public BaseModel()
    {
        if(ObjectId == null) ObjectId = new Guid(); 
        if(CreatedDateTime == null) CreatedDateTime = DateTime.Now;
    }

}

public abstract class DTBase
{
    public string? ClientID {get; set;}

    public DateTime? CreatedDateTime {get; set;}
}