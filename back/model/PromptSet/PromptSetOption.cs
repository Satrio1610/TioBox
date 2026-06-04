using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;

public partial class PromptSetOption: BaseModel
{
    public string? Name {get; set;}

    public bool? IsActive {get; set;} = true;

    public Guid? PromptOptionID {get; set;}

    public Guid? PromptSetCategoryID {get; set;}

    public virtual PromptCategory PromptCategory {get; set;}
    
    public virtual PromptOption PromptOption {get; set;}
}