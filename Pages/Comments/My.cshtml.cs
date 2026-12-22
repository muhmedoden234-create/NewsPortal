using NewsPortal.Models;
using NewsPortal.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace NewsPortal.Pages.Comments;

// Коментарі поточного користувача (доступ – лише після входу, див. Program.cs)
public class MyModel : PageModel
{
    private readonly ICommentService _comments;
    public MyModel(ICommentService comments) => _comments = comments;

    public List<Comment> Comments { get; private set; } = new();

    public async Task OnGetAsync() => Comments = await _comments.GetByUserAsync(User.GetUserId()!);

    public async Task<IActionResult> OnPostDeleteAsync(int commentId)
    {
        switch (await _comments.DeleteAsync(commentId, User.GetUserId()!))
        {
            case CommentDeleteResult.NotOwner: return Forbid();
            case CommentDeleteResult.NotFound: TempData["Error"] = "Коментар не знайдено."; break;
            default: TempData["Message"] = "Коментар видалено."; break;
        }
        return RedirectToPage();
    }
}
