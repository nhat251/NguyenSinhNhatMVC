using Microsoft.AspNetCore.Mvc;
using NguyenSinhNhatMVC.Helpers;
using Services.Interfaces;

namespace NguyenSinhNhatMVC.Pages.News
{
    public class MyModel : AppPageModel
    {
        private readonly INewsArticleService _newsArticleService;

        public MyModel(
            IConfiguration configuration,
            INewsArticleService newsArticleService) : base(configuration)
        {
            _newsArticleService = newsArticleService;
        }

        [BindProperty(SupportsGet = true)]
        public string? SearchTerm { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? Status { get; set; }

        [BindProperty(SupportsGet = true)]
        public int PageNumber { get; set; } = 1;

        public PaginatedList<DataAccessObjects.Entities.NewsArticle> Articles { get; private set; } =
            PaginatedList<DataAccessObjects.Entities.NewsArticle>.Create(Array.Empty<DataAccessObjects.Entities.NewsArticle>(), 1, 1);

        public IActionResult OnGet()
        {
            var guard = RequireStaffOnly();
            if (guard != null)
            {
                return guard;
            }

            LoadArticles();
            return Page();
        }

        public IActionResult OnPostDelete(string id)
        {
            var guard = RequireStaffOnly();
            if (guard != null)
            {
                return guard;
            }

            var existingArticle = _newsArticleService.GetNewsArticleById(id);
            if (existingArticle == null || existingArticle.CreatedById != CurrentUser!.AccountId)
            {
                SetError("You can only delete your own articles.");
                return RedirectToPage(new { SearchTerm, Status, PageNumber });
            }

            if (existingArticle.NewsStatus == true && existingArticle.UpdatedById == null)
            {
                SetError("Approved articles cannot be deleted.");
                return RedirectToPage(new { SearchTerm, Status, PageNumber });
            }

            _newsArticleService.DeleteNewsArticle(id);
            SetSuccess("Article deleted successfully.");
            return RedirectToPage(new { SearchTerm, Status, PageNumber });
        }

        private void LoadArticles()
        {
            IEnumerable<DataAccessObjects.Entities.NewsArticle> articles = _newsArticleService.GetNewsArticlesByAuthor(CurrentUser!.AccountId);

            if (!string.IsNullOrWhiteSpace(SearchTerm))
            {
                articles = articles.Where(article =>
                    (article.NewsTitle?.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    article.Headline.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase) ||
                    (article.NewsContent?.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase) ?? false));
            }

            articles = Status switch
            {
                "active" => articles.Where(article => article.NewsStatus == true),
                "pending" => articles.Where(article => article.NewsStatus != true),
                _ => articles
            };

            Articles = PaginatedList<DataAccessObjects.Entities.NewsArticle>.Create(articles, Math.Max(PageNumber, 1), 8);
        }
    }
}
