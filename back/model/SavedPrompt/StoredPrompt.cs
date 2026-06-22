using System.ComponentModel.DataAnnotations;
public partial class StoredPrompt : BaseModel
{
    [MaxLength(500)]
    public string? ImgUrl { get; set; }

    public string? Description { get; set; }

    public Guid? PromptSetID {get; set;}
    public virtual ICollection<StoredPromptsOption> StoredPromptsOptions {get; set;}= new List<StoredPromptsOption>(); 
}

public class DTStoredPrompt : DTBase
{
    public string? ImgURL {get; set;}

    public string? Description {get; set;}

    public string? PromptSetClientID {get; set;}

    public string? PromptSetName {get; set;}
    public List<DTStoredPromptOption> StoredOptions {get; set;} = new List<DTStoredPromptOption>();
}
