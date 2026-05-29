using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
public partial class PromptOption : BaseModel
{
    [MaxLength(200)]
    public string? Name { get; set; }

    [MaxLength(64)]
    public string? PromptCategoryId { get; set; }

    [MaxLength(64)]
    public string? OptionParentId { get; set; }

    [DefaultValue(true)]
    public bool? IsActive { get; set; }

    [ForeignKey(nameof(PromptCategoryId))]
    public virtual PromptCategory? PromptCategory {get; set;}

    [ForeignKey(nameof(OptionParentId))]
    public virtual PromptOption? OptionParent {get; set;}
}
