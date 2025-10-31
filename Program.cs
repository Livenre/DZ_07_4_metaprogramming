using System;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        string projectDir = Directory.GetParent(Directory.GetCurrentDirectory())!.Parent!.Parent!.FullName;
        string dataDir = Path.Combine(projectDir, "data");
        Directory.CreateDirectory(dataDir);

        string filePath = Path.Combine(dataDir, "user.json");

        Console.WriteLine("Оберіть дію:");
        Console.WriteLine("1) Зберегти профіль (save)");
        Console.WriteLine("2) Завантажити профіль (load)");
        Console.Write("Ваш вибір: ");
        string choice = Console.ReadLine() ?? "";

        if (choice == "1")
            SaveProfile(filePath);
        else if (choice == "2")
            LoadProfile(filePath);
        else
            Console.WriteLine("Невірна команда.");
    }

    static void SaveProfile(string filePath)
    {
        var profile = new UserProfile
        {
            Id = 1,
            FullName = "Іван Петренко",
            Email = "ivan.petrenko@example.com",
            RegisteredUtc = DateTimeOffset.UtcNow,
            IsInternal = true
        };

        var options = new JsonSerializerOptions
        {
            WriteIndented = true
        };

        string json = JsonSerializer.Serialize(profile, options);
        File.WriteAllText(filePath, json);

        Console.WriteLine($"\nПрофіль збережено у {filePath}");
        Console.WriteLine(json);
    }

    static void LoadProfile(string filePath)
    {
        if (!File.Exists(filePath))
        {
            Console.WriteLine("Файл не знайдено.");
            return;
        }

        string json = File.ReadAllText(filePath);
        var profile = JsonSerializer.Deserialize<UserProfile>(json);

        if (profile != null)
        {
            Console.WriteLine("\nЗавантажено профіль:");
            Console.WriteLine($"ID: {profile.Id}");
            Console.WriteLine($"Ім’я: {profile.FullName}");
            Console.WriteLine($"Email: {profile.Email}");
            Console.WriteLine($"Дата реєстрації (UTC): {profile.RegisteredUtc:O}");
        }
    }
}

public class UserProfile
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("full_name")]
    public string FullName { get; set; } = string.Empty;

    [JsonPropertyName("email")]
    public string Email { get; set; } = string.Empty;

    [JsonPropertyName("registered_utc")]
    public DateTimeOffset RegisteredUtc { get; set; }

    [JsonIgnore]
    public bool IsInternal { get; set; }
}
