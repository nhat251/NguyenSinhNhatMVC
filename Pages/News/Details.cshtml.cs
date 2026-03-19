using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;

namespace NguyenSinhNhatMVC.Pages.News
{
    public class DetailsModel : AppPageModel
    {
        private readonly INewsArticleService _newsArticleService;

        public DetailsModel(
            IConfiguration configuration,
            INewsArticleService newsArticleService) : base(configuration)
        {
            _newsArticleService = newsArticleService;
        }

        public DataAccessObjects.Entities.NewsArticle? Article { get; private set; }

        public IActionResult OnGet(string id)
        {
            Article = _newsArticleService.GetNewsArticleById(id);
            if (Article == null)
            {
                return RedirectToPage("/Index");
            }

            if (Article.NewsStatus != true && !(IsAdmin || IsStaff))
            {
                SetError("This article is not publicly visible yet.");
                return RedirectToPage("/Index");
            }

            return Page();
        }
    }
}
