using Microsoft.AspNetCore.Mvc.RazorPages;
using TypeO.Web.Services;

namespace TypeO.Web.Pages.Tutorial;

public class IndexModel : PageModel
{
    public IndexModel(TutorialService tutorials) => Tutorials = tutorials;

    public TutorialService Tutorials { get; }
}
