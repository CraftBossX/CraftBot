using System.Text.Json;

class Prompts
{
    public string system { get; set; } = "";
    public string summarize { get; set; } = "";

    public static Prompts Load()
    {
        string path = File.Exists("prompts.json") ? "prompts.json" : "prompts.example.json";
        return JsonSerializer.Deserialize<Prompts>(File.ReadAllText(path))!;
    }
}
