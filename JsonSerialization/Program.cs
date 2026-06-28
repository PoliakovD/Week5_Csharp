using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Unicode;


namespace JsonSerialization;

class Program
{
    static void Main(string[] args)
    {
        var persons = new List<Person>
        {
            new("Olga", 17, 125.54),
            new("Mike", 25, 500.12),
            new("Jack", 25, 500.12),
            new("Олег", 25, 500.12),
        };
        
        SavePersonsToJson(persons);
        var peresonsJson = LoadPersonsFromJson() ?? new List<Person>();
        foreach (Person person in peresonsJson)
            Console.WriteLine(person);
    }
    
    public class Person
    {
        [JsonPropertyName("Name")]
        public string FirstName { get; set; }
        public int Age { get; set; }
        public double Salary { get; set; }
        [JsonIgnore]
        const string Planet = "Earth";

        public Person(string FirstName, int Age, double Salary)
        {
            this.FirstName = FirstName;
            this.Age = Age;
            this.Salary = Salary;
        }

        public override string ToString()
        {
            return $"{this.FirstName} {this.Age} {this.Salary}";
        }
    }
    

    public static void SavePersonsToJson(List<Person> persons)
    {
        string personsPath = "persons.json";
        string json = JsonSerializer.Serialize(persons,new JsonSerializerOptions()
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.Create(UnicodeRanges.BasicLatin, UnicodeRanges.Cyrillic)
        });
        File.WriteAllText(personsPath, json);
    }
    public static List<Person>? LoadPersonsFromJson()
    {
        string personsPath = "persons.json";
        return JsonSerializer.Deserialize<List<Person>>(File.ReadAllText(personsPath));
    }
}