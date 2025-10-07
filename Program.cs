using System.Text.Json;

public class Program
{
    private static readonly string _base_url = "https://v2.jokeapi.dev";
    private static readonly List<string> _categories = new List<string> { "Programming", "Misc", "Pun", "Spooky", "Christmas" };
    private static readonly List<string> _joke_lang = new List<string> { "cs", "de", "en", "es", "fr", "pt" };

    public static async Task Main(string[] args)
    {
        await Menu();
    }

    public class Joke
    {
        public bool error { get; set; }
        public string? message { get; set; }
        public string? type { get; set; }
        public string? joke { get; set; }
        public string? setup { get; set; }
        public string? delivery { get; set; }
        public Flags? flags { get; set; }
        public int id { get; set; }
        public bool safe { get; set; }
        public string? lang { get; set; }

        public override string ToString()
        {
            if (error) return $"Error: {message}";
            if (type == "single") return $"Joke: {joke}";
            return $"Setup: {setup}\nDelivery: {delivery}";
        }
    }

    public class Flags
    {
        public bool nsfw { get; set; }
        public bool religious { get; set; }
        public bool political { get; set; }
        public bool racist { get; set; }
        public bool sexist { get; set; }
        public bool @explicit { get; set; }
    }

    public static async Task<Joke?> GetJoke(string lang, string category)
    {
        string[] parameters = { "safe-mode", $"lang={lang}" };
        string requestUrl = $"{_base_url}/joke/{category}?{string.Join("&", parameters)}";

        Console.WriteLine($"[DEBUG] Request URL: {requestUrl}");

        using HttpClient httpClient = new HttpClient();
        
        try
        {
            var response = await httpClient.GetAsync(requestUrl);

            if (!response.IsSuccessStatusCode)
            {
                Console.WriteLine($"[ERROR] HTTP Status: {response.StatusCode}");
                return null;
            }

            string responseContent = await response.Content.ReadAsStringAsync();
            var json = JsonDocument.Parse(responseContent);

            if (json.RootElement.TryGetProperty("error", out var errorProp) && errorProp.GetBoolean())
            {
                string? message = json.RootElement.GetProperty("message").GetString();
                Console.WriteLine($"[INFO] JokeAPI error: {message}");
                return null;
            }

            return JsonSerializer.Deserialize<Joke>(responseContent);
        }
        catch (HttpRequestException ex)
        {
            Console.WriteLine($"[EXCEPTION] HTTP error: {ex.Message}");
        }
        catch (JsonException ex)
        {
            Console.WriteLine($"[EXCEPTION] JSON deserialization error: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[EXCEPTION] General error: {ex.Message}");
        }

        return null;
    }

    public static async Task Menu()
    {
        Console.WriteLine("¿Quieres divertirte? (s/n)");
        if (Console.ReadLine()?.Trim().ToLower() != "s")
        {
            Console.WriteLine("Ni modo.");
            return;
        }

        Console.WriteLine("¿En qué idioma?");
        Console.WriteLine(string.Join(", ", _joke_lang));
        Console.Write("> ");
        string? lang = Console.ReadLine()?.Trim().ToLower();

        if (string.IsNullOrEmpty(lang) || !_joke_lang.Contains(lang))
        {
            Console.WriteLine("Idioma no soportado.");
            return;
        }

        Console.WriteLine("¿Algún tema en específico?");
        foreach (var category in _categories.Select((cat, i) => new { cat, i }))
        {
            Console.WriteLine($"{category.i}: {category.cat}");
        }

        Console.Write("> ");
        string? input = Console.ReadLine();

        if (!int.TryParse(input, out int categoryIndex) || categoryIndex < 0 || categoryIndex >= _categories.Count)
        {
            Console.WriteLine("Categoría inválida.");
            return;
        }

        string selectedCategory = _categories[categoryIndex];

        Console.Clear();
        Console.WriteLine("Cargando broma...");
        await Task.Delay(2000);
        Console.Clear();
        Console.WriteLine("Ya casi la encontramos...");
        await Task.Delay(2000);

        Joke? randomJoke = await GetJoke(lang, selectedCategory);

        if (randomJoke == null || randomJoke.error)
        {
            Console.WriteLine($"No se encontró ninguna broma: {(randomJoke?.message ?? "Error desconocido")}");
            return;
        }

        if (randomJoke.type == "single")
        {
            Console.WriteLine($"\n{randomJoke.joke}");
        }
        else if (randomJoke.type == "twopart")
        {
            Console.WriteLine($"\n{randomJoke.setup}");
            await Task.Delay(1500);
            Console.WriteLine($"{randomJoke.delivery}");
        }
    }
}