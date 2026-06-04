using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;

public partial class User: BaseModel
{
    public string? UserName {get; set;}
}