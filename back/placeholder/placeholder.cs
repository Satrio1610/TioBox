using System.Collections.Generic;

public static class Placeholder
{
    public static readonly Dictionary<string,List<string>> CharacterDictionary = new Dictionary<string,List<string>>(StringComparer.InvariantCultureIgnoreCase)
    {
       { "Superhero", new List<string>() {"Spider-Man (Peter Parker)","Spider-Man (Miles Morales)","Silk ","Spider-Gwen","Captain America (Steve Roger)","Batman ","Superman","Nightwing","Redhood","The Flash (Barry Allen)","Kamen Rider Black ","Kamen Rider Black RX","Kamen Rider Ichigo ","Kamen Rider Build ","Kamen Rider 555","Mighty Morphin Power Ranger","ToqGer","Original Super Hero"}
       },
        {
            "Souls_Series", new List<string>() {"Ostrava of Boletaria","Solaire of Astora","Artorias of the Abyss","Siegmeyer of Catarina","Lord's Blade Ciaran","Iron Knight Tarkus","Chosen Undead","Ashen One","Firekeeper (DS3)","Wolf ","The Owl ","Tarnished","Ranni the Witch" }
        },
        {
            "Disgaea", new List<string>() {"Valvatorez","Warrior/Fighter (M)","Warrior/Fighter (F)","Succubus","Prinny","Samurai (M)","Samurai (F)","Kunoichi","Ninja","Almaz","Princess Sapphire","Salvatore","Prism Ranger","Pleinair" }
        },
        {
            "Monster_Rancher", new List<string>() { "Pancho Species","Mocchi Species","Suezo Species","Piroros Species","Suzurin Species","Durahan Species","Tigers Species"}
        },
        {
            "Pokemon", new List<string> {"Chimecho","Charmander","Flareon","Bisharp","Gallade","Altaria","Mega Altaria","Mega Banette","Lanturn"}
        },
        {
            "Dorabase", new List<string>{"Doraemon","Kuroemon","Shiroemon"}
        },
        {
            "Fire_Emblem", new List<string>{"Chrom","Robin (M)","Robin (F)","Corrin (F)","Edelgard","Sakura","Byleth (M)","Morgan (M) ","Julia ","Roy ","Titania","Anna","Alear (F)","Dimitri","Nifl","Laevatein","Sharena","Athena","Mia","Flora","Katarina","Sophia","Sanaki","Minerva","Est","Tana","Ingrid"}
        },
        {
            "Genshin_Impact", new List<string>{"Klee","Noelle","Lynette","Kazuha","Amber","Lumine","Gorou","Cyno","Kuki Shinobu ","Yanfei ","Nahida","Ineffa","Ganyu","Sangonomiya Kokomi ","Albedo ","Furina","Mualani","Citlali","Flin","Durin ","Freminet","Layla","Faruzan","Lumine","Xiao","Bennet","Wanderer","Raiden Shogun"}
        },
        {
            "Arknights", new List<string>{"Astesia","Amiya ","Perfurmer","Beeswax","FlameTail","Archetto","Ceobe","Vigna","Surtr","Skyfire","Ayerscarpe","Mulberry","Scene","Podenco","Heavyrain","Pinecone"}
        },
        {
            "Dragalia_Lost", new List<string>{ "Nobunaga","Lea","Laxi","Ramona","Emma","Odetta","Mitsuba","Renee","Xainfried","Pinon","Noelle","Amane","Delphi","Curran","Sazanka","Serena","Lathna","Grace","Heinwald","The Prince" }
        },
        {
             "Umamusume", new List<string> {"King Halo","Fine Motion ","El Condor Pasa","Grass Wonder","Mejiro Mcqueen","Mejiro dober","Silence Suzuka","Sakura Chiyono O","Yaeno Muteki","Nice Nature","Mihono Bourbon"}
        }
    };

    private static readonly List<string> MoodList = new List<string>()
    {
        "Cheerful","Light","Playful","Relaxed","Pleasant","Festive","Serene","Joyful","Silly ","Comfortable","Comedic","Negative","Ugly","Sombre","Pensive","Depressed","Sad","Sour","Tense","Awkward","Desperate","Heartbroken","Disappointed","Melancholic","Mellow","Rebellious","Serious","Reminscent","Reflective","Thoughtful","Contemplative","Usual","Lazy ","Daydreaming","Guarded","Focused"
    };


    public static readonly Dictionary<string,List<string>> PromptDictionary = new Dictionary<string,List<string>>(StringComparer.InvariantCultureIgnoreCase)
    {
        {"Mood", MoodList},
    };

}

