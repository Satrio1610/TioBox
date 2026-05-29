using System.ComponentModel.DataAnnotations;
public partial class StoredPrompt : BaseModel
{
    [MaxLength(500)]
    public string? ImgUrl { get; set; }

    public string? Description { get; set; }
}
