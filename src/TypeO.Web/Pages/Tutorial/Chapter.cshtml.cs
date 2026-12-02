using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TypeO.Web.Services;

namespace TypeO.Web.Pages.Tutorial;

public class ChapterModel : PageModel
{
    private readonly TutorialService tutorials;

    public ChapterModel(TutorialService tutorials) => this.tutorials = tutorials;

    public TutorialChapter Chapter { get; private set; } = null!;
    public TutorialSection? Section { get; private set; }
    public int SectionIndex { get; private set; }

    public IActionResult OnGet(string chapterSlug, string? sectionSlug)
    {
        var chapter = tutorials.FindChapter(chapterSlug);
        if (chapter == null)
            return NotFound();

        Chapter = chapter;
        if (sectionSlug != null)
        {
            SectionIndex = Chapter.Sections.FindIndex(s =>
                string.Equals(s.Slug, sectionSlug, StringComparison.OrdinalIgnoreCase));
            if (SectionIndex < 0)
                return NotFound();
            Section = Chapter.Sections[SectionIndex];
        }

        return Page();
    }
}
