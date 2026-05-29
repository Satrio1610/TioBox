using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public partial class StoredPromptsOption : BaseModel
{
    [MaxLength(64)]
    public string? PromptOptionID { get; set; }

    [MaxLength(64)]
    public string? StoredPromptID { get; set; }

    [DefaultValue(true)]
    public bool IsSelected { get; set; }

    [ForeignKey(nameof(PromptOptionID))]
    public virtual PromptOption PromptOption {get; set;}

    [ForeignKey(nameof(StoredPromptID))]
    public virtual StoredPrompt StoredPrompt {get; set;}
}
