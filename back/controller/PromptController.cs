
using System.Data;
using System.Text.Json;
using Image_prompt_randomizer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;

[ApiController]
[Route("api/[controller]")]
public class PromptController: ControllerBase
{
    [HttpGet]
    public ActionResult<PromptCategory> GetPromptCategory()
    {
        PromptCategory pcc = null; 
        var json = ""; 
        using(PromptContext pc = new PromptContext())
        {
            pcc = pc.Promptcategories.First(x => x.ObjectId ==  new Guid("5fec0bc1-5ffa-11f1-aece-74563c609ad3"));
            
        json = JsonSerializer.Serialize(pcc);
        }

        return Ok(json); 
    }

    [HttpGet]
    [Route("h")]
    public ActionResult GetHomePagePrompts()
    {
        
        using(PromptContext pc = new PromptContext())
        {
            
            var outputParameter = new MySqlParameter("@outputparameter", MySqlDbType.JSON);
            outputParameter.Value = null; 
            outputParameter.Direction = ParameterDirection.Output;
            var a = pc.Database.ExecuteSqlRaw( 
                $@"call homepage_prompts('title/series','character',true,'mood',false, @outputparameter);",
                outputParameter
            );
            Console.WriteLine(outputParameter.Value);
            return Ok(outputParameter.Value); 
        }

        return Ok(); 
    }


    [HttpPost]
    [Route("category")]
    public ActionResult CreateNewCategory(PromptCategory pcc)
    {
        using(PromptContext pc = new PromptContext())
        {
            var x = pc.Promptcategories.Find([pcc.ObjectId]);

            if(x == null)
            {
                pc.Promptcategories.Add(pcc);
                pc.SaveChanges(); 
                return Ok($"Created: {pcc.ObjectId}");
            }
            else
            {
                return Ok($"Updated: {pcc.ObjectId}");
            }
        }

    }
    
    [HttpGet]
    [Route("{category}")]
    public ActionResult<List<string>> GetCategoriesAndMembers(string category)
    {
        try
        {
            if(category.Equals("character", StringComparison.InvariantCultureIgnoreCase))
            {
                return Placeholder.CharacterDictionary.Keys.ToList(); 
            }
            else if(Placeholder.CharacterDictionary.ContainsKey(category))
            {
                return Placeholder.CharacterDictionary[category];
            }
            else
            {
                return NotFound();
            }

        }
        catch (Exception ex)
        {
            return BadRequest();
        }
    }

    [HttpGet]
    [Route("Random")]
    public ActionResult<string> GetRandomPrompt()
    {
        var rnd = new Random(); 
        
        Dictionary<string,string> r = new Dictionary<string, string>(); 
        GetRandomCharacter(rnd, r);
        GetRandomPrompt(rnd, r);

        //character will always be selected
        return JsonSerializer.Serialize(r);
    }

    private void GetRandomCharacter(Random rnd,Dictionary<string,string> r)
    {
        List<string> seriesList = Placeholder.CharacterDictionary.Keys.ToList<string>();  
        string series = seriesList[rnd.Next(0, seriesList.Count)];
        string character = Placeholder.CharacterDictionary[series][rnd.Next(0,Placeholder.CharacterDictionary[series].Count)];
        r.Add(nameof(character),$"{series} - {character}");
    }

    private void GetRandomPrompt(Random rnd, Dictionary<string,string> r)
    {
        List<(string,string)> lss = new List<(string,string)>(); 
        HashSet<string> hs = new HashSet<string>(); 
        List<string> pk = Placeholder.PromptDictionary.Keys.ToList(); 
        int amount = Math.Max(1,rnd.Next(0,Placeholder.PromptDictionary.Count));
        
        for(int i = 0; i < amount ; i++)
        {
            string s = pk[rnd.Next(0,Placeholder.PromptDictionary.Count)];
            if(hs.Add(s))
            {
                string selected = Placeholder.PromptDictionary[s][rnd.Next(0,Placeholder.PromptDictionary[s].Count)];
                r.Add(s.ToLower(),selected);
            }
        }
    }

}