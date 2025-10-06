namespace Ejemplo2.Models
{
    public class Person
    {
        public string Name { get; set; } = string.Empty;
        public string Height { get; set; } = string.Empty;
        public string Mass { get; set; } = string.Empty;
        public string Hair_Color { get; set; } = string.Empty;
        public string Skin_Color { get; set; } = string.Empty;
        public string Eye_Color { get; set; } = string.Empty;
        public string Birth_Year { get; set; } = string.Empty;
        public string Gender { get; set; } = string.Empty;
        public string Homeworld { get; set; } = string.Empty;
        public List<string> Films { get; set; } = new List<string>();
        public List<string> Species { get; set; } = new List<string>();
        public List<string> Vehicles { get; set; } = new List<string>();
        public List<string> Starships { get; set; } = new List<string>();
        public DateTime Created { get; set; }
        public DateTime Edited { get; set; }
        public string Url { get; set; } = string.Empty;
    }

    public class PersonResponse
    {
        public int Count { get; set; }
        public string? Next { get; set; }
        public string? Previous { get; set; }
        public List<Person> Results { get; set; } = new List<Person>();
    }
}