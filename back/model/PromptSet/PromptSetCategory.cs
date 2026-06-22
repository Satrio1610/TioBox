using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;

/// <summary>
/// Categories selected to form a set of prompt 
/// </summary>
public partial class PromptSetCategory: BaseModel
{
    public int? DisplayIndex {get; set;}

    public string? Name {get; set;}
    public Guid? PromptSetID {get; set;}
    public Guid? PromptCategoryID {get; set;}

    public Guid? ParentFilterID {get; set;}

    public Guid? SetCategoryParentID {get; set;}
    
    public bool? IsActive {get; set;} = true; 

    public virtual PromptCategory PromptCategory {get; set;}

    public virtual PromptOption OptionParent {get; set;}

    public virtual PromptSetCategory PromptSetCategoryParent {get; set;}

    public virtual ICollection<PromptSetOption> PromptSetOptions {get; set;}= new List<PromptSetOption>();
    
}

public partial class DTPromptSetCategory
{
    public int? DisplayIndex {get; set;}
    public string? PromptCategoryClientID {get; set;}
    public string? CategoryClientID {get; set;}
    public string? PromptSetCategoryClientID { get; set; }
    public string? CategoryName {get; set;}
    public bool? IsActive {get; set;}

}