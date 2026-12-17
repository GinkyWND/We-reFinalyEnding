namespace MewgenicsCatalog.Models;

public class Cat
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string CatClass { get; set; } = string.Empty;
    public int Age { get; set; }
    public string? Mutations { get; set; }
    public string? Description { get; set; }

    // Фото хранятся прямо в базе данных
    public byte[]? ImageData { get; set; }
    public string? ImageContentType { get; set; }
}
