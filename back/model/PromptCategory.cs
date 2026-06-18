using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Image_prompt_randomizer;
using Microsoft.EntityFrameworkCore.Storage;

[Table("promptcategory")]
public partial class PromptCategory : BaseModel
{
    [MaxLength(200)]
    public string? Name { get; set; }
    
    [ForeignKey(nameof(Parent))]
    public Guid? ParentID { get; set; }

    
    public  virtual PromptCategory? Parent {get; set;}
    
    public virtual ICollection<PromptOption> Options {get; set;} = new List<PromptOption>();
}

public partial class DPromptCategory : DTBase
{
    
}