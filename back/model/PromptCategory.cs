using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("promptcategory")]
public partial class PromptCategory : BaseModel
{
    [MaxLength(200)]
    public string? Name { get; set; }

    [DefaultValue(true)]
    public bool? IsActive { get; set; }
    
    [ForeignKey(nameof(Parent))]
    public string? ParentID { get; set; }

    
    public virtual PromptCategory? Parent {get; set;}

    public virtual ICollection<PromptOption> Options {get; set;}
}
