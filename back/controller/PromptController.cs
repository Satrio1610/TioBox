
using System.Data;
using System.Linq;
using System.Security.Cryptography;
using Image_prompt_randomizer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;

[ApiController]
[Route("api/[controller]")]
public class PromptController : ControllerBase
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
        .First(x => x.ObjectId == new Guid("5fec0bc1-5ffa-11f1-aece-74563c609ad3"));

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
        var outputParameter = new MySqlParameter("@outputparameter", MySqlDbType.JSON)
        {
            Value = null,
            Direction = ParameterDirection.Output
        };

        _pc.Database.ExecuteSqlRaw(
           $@"call homepage_prompts('title/series','character',true,'mood',false, @outputparameter);",
           outputParameter
           );

        Console.WriteLine(outputParameter.Value);
        return Ok(outputParameter.Value);
    }

    [HttpGet]
    [Route("PromptPageSet")]
    public ActionResult GetPromptPageSet(string clientID = null)
    {
        RandomNumberGenerator a = RandomNumberGenerator.Create();
        var sets = _pc.PromptSets.Where(ps => ps.IsDeleted == false && ps.IsActive == true && (clientID == null || ps.ClientID == clientID))
        .Include(x => x.SetCategories.Where(psc => psc.IsDeleted == false && psc.IsActive == true))
        .ThenInclude(x => x.PromptSetOptions.Where(pso => pso.IsDeleted == false && pso.IsActive == true))
        .ThenInclude(x => x.PromptOption)
        // .Select(
        //     set => new
        //     {
        //         SetClientID = set.ClientID, 
        //         SetName = set.Name, 
        //         Categories = set.SetCategories.Select( cat =>  new
        //         {
        //             CatDisplayIndex = cat.DisplayIndex, 
        //             CatObjectID = cat.ObjectId, 
        //             CatClientID = cat.ClientID, 
        //             CatParentObjectID = cat.SetCategoryParentID, 
        //             CatName = cat.Name,
        //             CatOptions =  cat.PromptSetOptions.Select( pso => new
        //                 {
        //                     OptObjectID = pso.PromptOptionID,
        //                     OptParentObjectID = pso.PromptOption.OptionParentId,
        //                     CatOptClientID = pso.ClientID, 
        //                     CatOptName = pso.Name,
        //                     rand = EF.Functions.Random()
        //                 })
        //         })
        //     }
        // )
        .ToList();

        List<DTStoredPrompt> result = new List<DTStoredPrompt>();
        foreach (var set in sets)
        {
            DTStoredPrompt dts = new DTStoredPrompt();
            dts.ClientID = Guid.NewGuid().ToString();
            dts.PromptSetClientID = set.ClientID;
            dts.PromptSetName = set.Name;

            set.SetCategories.OrderBy(x => x.SetCategoryParentID);
            Dictionary<Guid?, Guid?> catIDResultID = new Dictionary<Guid?, Guid?>();
            List<PromptSetCategory> pendingList = new List<PromptSetCategory>();

            foreach (var cat in set.SetCategories)
            {
                DTStoredPromptOption dspo = new DTStoredPromptOption();
                dspo.IsSelected = false;
                dspo.PromptSetCategoryClientID = cat.ClientID;
                dspo.PromptCategoryName = cat.Name;

                // cat.PromptSetOptions.OrderBy(x => x.rand);
                PromptSetOption selectedOption = null;

                // if somehow the category is loaded with no active options.
                if (cat.PromptSetOptions.Count > 0)
                {
                    selectedOption = cat.PromptSetOptions.ElementAt(RandomNumberGenerator.GetInt32(0, cat.PromptSetOptions.Count));
                    if (cat.SetCategoryParentID != null)
                    {
                        if (catIDResultID.ContainsKey(cat.SetCategoryParentID))
                        {
                            var filtered = cat.PromptSetOptions.Where(x => x.PromptOption.OptionParentId == catIDResultID[cat.SetCategoryParentID]);
                            selectedOption = filtered.ElementAt(RandomNumberGenerator.GetInt32(0, filtered.Count()));

                        }
                        else
                        {
                            pendingList.Add(cat);
                            continue;
                        }
                    }
                }

                dspo.PromptOptionClientID = selectedOption?.PromptOption?.ClientID;
                dspo.PromptOptionName = selectedOption?.Name;

                catIDResultID[cat.ObjectId] = selectedOption?.PromptOption?.ObjectId;
                dts.StoredOptions.Add(dspo);
            }

            while (pendingList.Count > 0)
            {
                List<PromptSetCategory> newList = new List<PromptSetCategory>();
                foreach (var pcat in pendingList)
                {
                    if (catIDResultID.ContainsKey(pcat.SetCategoryParentID))
                    {
                        DTStoredPromptOption dspo = new DTStoredPromptOption();
                        dspo.IsSelected = false;
                        dspo.PromptSetCategoryClientID = pcat.ClientID;
                        dspo.PromptCategoryName = pcat.Name;

                        var filtered = pcat.PromptSetOptions.Where(x => x.PromptOption.OptionParentId == catIDResultID[pcat.SetCategoryParentID]);
                        var selectedOption = filtered.ElementAt(RandomNumberGenerator.GetInt32(0, filtered.Count()));

                        dspo.PromptOptionClientID = selectedOption?.PromptOption.ClientID;
                        dspo.PromptOptionName = selectedOption?.Name;
                        catIDResultID[pcat.ObjectId] = selectedOption?.PromptOption.ObjectId;
                        dts.StoredOptions.Add(dspo);
                    }
                    else
                    {
                        newList.Add(pcat);
                    }
                }

                // in case there is issue with generating the random option based on the parent, create empy result. 
                // asume if the count stays the same , there is an issue. 
                if(pendingList.Count == newList.Count)
                {
                    foreach(var pcat in pendingList)
                    {
                        DTStoredPromptOption dspo = new DTStoredPromptOption();
                        dspo.IsSelected = false;
                        dspo.PromptSetCategoryClientID = pcat.ClientID;
                        dspo.PromptCategoryName = pcat.Name;
                        dts.StoredOptions.Add(dspo);
                    }
                    break; 
                }

                pendingList = newList;
            }

            result.Add(dts);
        }

        return Ok(result);
    }

}