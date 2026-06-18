using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;

/// <summary>
/// 
/// </summary>
public partial class PromptSet : BaseModel
{
    public string Name {get; set;}
    [DefaultValue(true)]
    public bool IsActive { get; set; }

    public virtual ICollection<PromptSetCategory> SetCategories { get; set;} = new List<PromptSetCategory>(); 

 }


public class DTPromptSet : DTBase
{
   public DTPromptSetResult SetResult {get; set;}   
}

public class DTPromptSetResult
{
    List<DTResultSetOption> ResultOptions {get; set;}
}