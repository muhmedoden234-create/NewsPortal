using NewsPortal.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Options;

namespace NewsPortal.Pages;

public class AboutModel : PageModel
{
    public AboutModel(IOptions<NewsOptions> options) => Options = options.Value;

    public NewsOptions Options { get; }
    public string ServerTime { get; private set; } = "";

    public void OnGet()
    {
        ServerTime = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");
    }
}
