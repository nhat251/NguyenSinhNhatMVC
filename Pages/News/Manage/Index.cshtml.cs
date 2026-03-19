using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using NguyenSinhNhatMVC.Helpers;
using NguyenSinhNhatMVC.Hubs;
using Services.Interfaces;

namespace NguyenSinhNhatMVC.Pages.News.Manage
{
    public class IndexModel : AppPageModel
    {
        private readonly INewsArticleService _newsArticleService;
        private readonly IHubContext<EditorialNotificationHub> _hubContext;

        public IndexModel(
            IConfiguration configuration,
            INewsArticleService newsArticleService,
            IHubContext<EditorialNotificationHub> hubContext) : base(configuration)
        {
            _newsArticleService = newsArticleService;
            _hubContext = hubContext;
        }

        [BindProperty(SupportsGet = true)]
        public string? SearchTerm { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? Status { get; set; }

        [BindProperty(SupportsGet = true)]
        public int PageNumber { get; set; } = 1;

        public PaginatedList<DataAccessObjects.Entities.NewsArticle> Articles { get; private set; } =
            PaginatedList<DataAccessObjects.Entities.NewsArticle>.Create(Array.Empty<DataAccessObjects.Entities.NewsArticle>(), 1, 1);

        public int TotalArticles { get; private set; }
        public int PublishedArticles { get; private set; }
        public int PendingArticles { get; private set; }

        public IActionResult OnGet()
        {
            var guard = RequireStaffOrAdmin();
            if (guard != null)
            {
                return guard;
            }

            LoadArticles();
            return Page();
        }

        public IActionResult OnPostDelete(string id)
        {
            var guard = RequireStaffOrAdmin();
            if (guard != null)
            {
                return guard;
            }

            var existingArticle = _newsArticleService.GetNewsArticleById(id);
            if (existingArticle == null)
            {
                SetError("Article not found.");
                return RedirectToPage(new { SearchTerm, Status, PageNumber });
            }

            if (existingArticle.NewsStatus == true && existingArticle.UpdatedById == null)
            {
                SetError("Approved articles cannot be deleted.");
                return RedirectToPage(new { SearchTerm, Status, PageNumber });
            }

            if (!_newsArticleService.CanUserModifyNews(id, CurrentUser!.AccountId, CurrentUser.AccountRole ?? 0, AdminRole))
            {
                SetError("You cannot delete this article.");
                return RedirectToPage(new { SearchTerm, Status, PageNumber });
            }

            _newsArticleService.DeleteNewsArticle(id);
            SetSuccess("Article deleted successfully.");
            return RedirectToPage(new { SearchTerm, Status, PageNumber });
        }

        public async Task<IActionResult> OnPostApprove(string id)
        {
            var guard = RequirePublisher();
            if (guard != null)
            {
                return guard;
            }

            if (_newsArticleService.ApproveNewsArticle(id))
            {
                await _hubContext.Clients
                    .Group(EditorialNotificationConstants.PublishReviewersGroup)
                    .SendAsync("ArticlePublished", new { ArticleId = id });

                SetSuccess("Article published successfully.");
            }
            else
            {
                SetError("Unable to publish this article.");
            }

            return RedirectToPage(new { SearchTerm, Status, PageNumber });
        }

        private void LoadArticles()
        {
            var allArticles = _newsArticleService.GetAllNewsArticles();
            TotalArticles = allArticles.Count;
            PublishedArticles = allArticles.Count(article => article.NewsStatus == true);
            PendingArticles = allArticles.Count(article => article.NewsStatus != true);

            IEnumerable<DataAccessObjects.Entities.NewsArticle> filteredArticles = string.IsNullOrWhiteSpace(SearchTerm)
                ? allArticles
                : _newsArticleService.SearchNewsArticles(SearchTerm, false);

            filteredArticles = Status switch
            {
                "active" => filteredArticles.Where(article => article.NewsStatus == true),
                "pending" => filteredArticles.Where(article => article.NewsStatus != true),
                _ => filteredArticles
            };

            Articles = PaginatedList<DataAccessObjects.Entities.NewsArticle>.Create(filteredArticles, Math.Max(PageNumber, 1), 8);
        }
    }
}
