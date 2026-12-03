using System.Text.Json;

namespace TypeO.Web.Services;

public class TutorialService
{
    public TutorialService(IWebHostEnvironment environment)
    {
        var path = Path.Combine(environment.ContentRootPath, "tutorials.json");
        var registry = JsonSerializer.Deserialize<TutorialRegistry>(
            File.ReadAllText(path), new JsonSerializerOptions(JsonSerializerDefaults.Web))
            ?? throw new InvalidOperationException($"Could not read {path}");
        Chapters = registry.Chapters;
    }

    public IReadOnlyList<TutorialChapter> Chapters { get; }

    public TutorialChapter? FindChapter(string slug) =>
        Chapters.FirstOrDefault(c => string.Equals(c.Slug, slug, StringComparison.OrdinalIgnoreCase));
}

public class TutorialRegistry
{
    public required List<TutorialChapter> Chapters { get; init; }
}

public class TutorialChapter
{
    public required string Slug { get; init; }
    public required string Title { get; init; }
    public required string Description { get; init; }
    public required List<TutorialSection> Sections { get; init; }
    public required TutorialProject Project { get; init; }
}

public class TutorialSection
{
    public required string Slug { get; init; }
    public required string Title { get; init; }
    public required string Description { get; init; }
    public required List<TutorialStep> Steps { get; init; }
}

public class TutorialStep
{
    public required string Title { get; init; }
    public required string Instruction { get; init; }
    public string? Code { get; init; }
    public TutorialImage? Image { get; init; }
    public TutorialDownload? Download { get; init; }
}

public class TutorialDownload
{
    public required string Path { get; init; }
    public required string Label { get; init; }
}

public class TutorialImage
{
    public required string Path { get; init; }
    public required string Alt { get; init; }
    public string? Caption { get; init; }
}

public class TutorialProject
{
    public required string Path { get; init; }
    public required string Instructions { get; init; }
}
