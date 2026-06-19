using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public partial class StoredPromptsOption : BaseModel
{
    public int? DisplayIndex {get; set;}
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
public partial class DTStoredPromptOption
{
    public string? ClientID {get; set;}
    public bool? IsSelected {get; set;}
    public string? PromptCategoryClientID {get; set;}
    public string? PromptOptionClientID {get; set;}

    public string? PromptCategoryName {get; set;}
    public string? PromptOptionName {get; set;}
}

