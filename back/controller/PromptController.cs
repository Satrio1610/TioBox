
using System.Data;
using System.Linq; 
using Image_prompt_randomizer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;

[ApiController]
[Route("api/[controller]")]
public class PromptController: ControllerBase
{
    private readonly PromptContext _pc; 

    public PromptController(PromptContext context)
    {
        _pc = context;    
    }

    [HttpGet]
    public ActionResult<PromptCategory> GetPromptCategory()
    {
        PromptCategory pcc = null; 
        var json = ""; 
        pcc = _pc.Promptcategories
        //.Include(x => x.Options)
        //.ThenInclude(x => x.OptionParent)
        .First(x => x.ObjectId ==  new Guid("5fec0bc1-5ffa-11f1-aece-74563c609ad3"));
        
        Console.Write(Environment.NewLine);
        Console.WriteLine("retrieved data");
        Console.WriteLine(Environment.NewLine);
        //json = JsonSerializer.Serialize(pcc);
        
        return Ok(pcc); 
    }

    [HttpGet]
    [Route("h")]
    public ActionResult GetHomePagePrompts()
    {
        var outputParameter = new MySqlParameter("@outputparameter", MySqlDbType.JSON) {
            Value = null, 
            Direction = ParameterDirection.Output};
  
         _pc.Database.ExecuteSqlRaw( 
            $@"call homepage_prompts('title/series','character',true,'mood',false, @outputparameter);",
            outputParameter
            );

        Console.WriteLine(outputParameter.Value);
        return Ok(outputParameter.Value); 
    }

    [HttpGet]
    [Route("SetsSetup")]
    public ActionResult GetPromptSet()
    {
        var sets = _pc.PromptSets
        .Include(x => x.SetCategories)
        .ThenInclude(x => x.PromptCategory)
        .Select(
            ps => new DTStoredPrompt
            {
                PromptSetName =  ps.Name,
                ClientID = ps.ClientID,
                StoredOptions = ps.SetCategories.Select(x => new DTStoredPromptOption{
                                                          IsSelected = false,
                                                          PromptCategoryClientID = x.PromptCategory.ClientID, 
                                                          PromptCategoryName = x.PromptCategory.Name,      
                                                        }).ToList()

            }
        ).ToList();  

        sets.ForEach(x => x.StoredOptions.ForEach( x => x.ClientID = Guid.NewGuid().ToString()));

        return Ok(sets); 
    }

}