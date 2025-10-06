namespace Ejemplo2.Models
{
    public class Champion
    {
        public string Id { get; set; } = string.Empty;
        public string Key { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Blurb { get; set; } = string.Empty;
        public ChampionInfo Info { get; set; } = new ChampionInfo();
        public ChampionImage Image { get; set; } = new ChampionImage();
        public List<string> Tags { get; set; } = new List<string>();
        public string Partype { get; set; } = string.Empty;
        public ChampionStats Stats { get; set; } = new ChampionStats();
    }

    public class ChampionInfo
    {
        public int Attack { get; set; }
        public int Defense { get; set; }
        public int Magic { get; set; }
        public int Difficulty { get; set; }
    }

    public class ChampionImage
    {
        public string Full { get; set; } = string.Empty;
        public string Sprite { get; set; } = string.Empty;
        public string Group { get; set; } = string.Empty;
        public int X { get; set; }
        public int Y { get; set; }
        public int W { get; set; }
        public int H { get; set; }
    }

    public class ChampionStats
    {
        public double Hp { get; set; }
        public double Hpperlevel { get; set; }
        public double Mp { get; set; }
        public double Mpperlevel { get; set; }
        public double Movespeed { get; set; }
        public double Armor { get; set; }
        public double Armorperlevel { get; set; }
        public double Spellblock { get; set; }
        public double Spellblockperlevel { get; set; }
        public double Attackrange { get; set; }
        public double Hpregen { get; set; }
        public double Hpregenperlevel { get; set; }
        public double Mpregen { get; set; }
        public double Mpregenperlevel { get; set; }
        public double Crit { get; set; }
        public double Critperlevel { get; set; }
        public double Attackdamage { get; set; }
        public double Attackdamageperlevel { get; set; }
        public double Attackspeedperlevel { get; set; }
        public double Attackspeed { get; set; }
    }

    public class ChampionResponse
    {
        public string Type { get; set; } = string.Empty;
        public string Format { get; set; } = string.Empty;
        public string Version { get; set; } = string.Empty;
        public Dictionary<string, Champion> Data { get; set; } = new Dictionary<string, Champion>();
    }

    public class ChampionListResponse
    {
        public List<Champion> Champions { get; set; } = new List<Champion>();
        public int Count { get; set; }
        public string? Next { get; set; }
        public string? Previous { get; set; }
    }
}