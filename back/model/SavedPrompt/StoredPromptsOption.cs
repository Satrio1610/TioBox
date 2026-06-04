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
