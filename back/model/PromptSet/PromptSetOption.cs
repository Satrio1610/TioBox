using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;

/// <summary>
/// Options tied to the Categories selected to form the prompt set for random prompt generation 
/// User can choose to set an option as inactive. when its set to inactive, they will not appear as possibler esult
/// </summary>
public partial class PromptSetOption: BaseModel
{
    public string? Name {get; set;}

    public bool? IsActive {get; set;} = true;

    public Guid? PromptOptionID {get; set;}

    public Guid? PromptSetCategoryID {get; set;}

    public virtual PromptCategory PromptCategory {get; set;}
    
    public virtual PromptOption PromptOption {get; set;}
}

public partial class DTPromptSetOption : DTBase
{
    public bool? IsActive {get; set;}
    public string? CategoryClientID {get; set;}
    public string? OptionClientID {get; set;}

}


