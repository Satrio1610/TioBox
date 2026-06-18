using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public partial class StoredPromptsOption : BaseModel
{
    public Guid? PromptOptionID { get; set; }

    public Guid? StoredPromptID { get; set; }

    [DefaultValue(true)]
    public bool IsSelected { get; set; } = true; 

    [ForeignKey(nameof(PromptOptionID))]
    public virtual PromptOption PromptOption {get; set;}

    // [ForeignKey(nameof(StoredPromptID))]
    // public virtual StoredPrompt StoredPrompt {get; set;}
}


/// <summary>
/// 
/// </summary>
public partial class DTResultSetOption: DTBase
{
    public bool? IsSelected {get; set;}
    public Guid? PromptCategoryID {get; set;}
    public Guid? PromptOptionID {get; set;}
}

