using Microsoft.AspNetCore.Mvc;
using NguyenSinhNhatMVC.ViewModels;
using Services.Interfaces;

namespace NguyenSinhNhatMVC.Pages.Admin.Reports
{
    public class IndexModel : AppPageModel
    {
        private readonly INewsArticleService _newsArticleService;

        public IndexModel(
            IConfiguration configuration,
            INewsArticleService newsArticleService) : base(configuration)
        {
            _newsArticleService = newsArticleService;
        }

        [BindProperty]
        public ReportViewModel Input { get; set; } = new();

        public int TotalArticles { get; private set; }
        public int ActiveArticles { get; private set; }
        public int InactiveArticles { get; private set; }
        public int UniqueCategories { get; private set; }
        public int UniqueAuthors { get; private set; }
        public IReadOnlyList<KeyValuePair<string, int>> CategoryStatistics { get; private set; } = Array.Empty<KeyValuePair<string, int>>();
        public IReadOnlyList<KeyValuePair<string, int>> AuthorStatistics { get; private set; } = Array.Empty<KeyValuePair<string, int>>();
        public IReadOnlyList<DataAccessObjects.Entities.NewsArticle> Articles { get; private set; } = Array.Empty<DataAccessObjects.Entities.NewsArticle>();

        public IActionResult OnGet()
        {
            var guard = RequireAdmin();
            if (guard != null)
            {
                return guard;
            }

            Input = new ReportViewModel
            {
                StartDate = DateTime.Now.AddMonths(-1).Date,
                EndDate = DateTime.Now.Date
            };

            PopulateReport();
            return Page();
        }

        public IActionResult OnPost()
        {
            var guard = RequireAdmin();
            if (guard != null)
            {
                return guard;
            }

            if (!ModelState.IsValid)
            {
                return Page();
            }

            if (Input.StartDate > Input.EndDate)
            {
                ModelState.AddModelError(string.Empty, "Start date must be before end date.");
                return Page();
            }

            PopulateReport();
            return Page();
        }

        private void PopulateReport()
        {
            Input.Statistics = _newsArticleService.GetNewsStatisticsByDateRange(Input.StartDate, Input.EndDate);
            TotalArticles = Input.Statistics.TryGetValue("TotalArticles", out var total) ? Convert.ToInt32(total) : 0;
            ActiveArticles = Input.Statistics.TryGetValue("ActiveArticles", out var active) ? Convert.ToInt32(active) : 0;
            InactiveArticles = Input.Statistics.TryGetValue("InactiveArticles", out var inactive) ? Convert.ToInt32(inactive) : 0;
            UniqueCategories = Input.Statistics.TryGetValue("UniqueCategories", out var categories) ? Convert.ToInt32(categories) : 0;
            UniqueAuthors = Input.Statistics.TryGetValue("UniqueAuthors", out var authors) ? Convert.ToInt32(authors) : 0;
            CategoryStatistics = Input.Statistics.TryGetValue("CategoryStatistics", out var categoryStats)
                && categoryStats is IEnumerable<KeyValuePair<string, int>> categoryPairs
                ? categoryPairs.ToList()
                : Array.Empty<KeyValuePair<string, int>>();
            AuthorStatistics = Input.Statistics.TryGetValue("AuthorStatistics", out var authorStats)
                && authorStats is IEnumerable<KeyValuePair<string, int>> authorPairs
                ? authorPairs.ToList()
                : Array.Empty<KeyValuePair<string, int>>();
            Articles = Input.Statistics.TryGetValue("NewsArticles", out var articles)
                && articles is IEnumerable<DataAccessObjects.Entities.NewsArticle> newsArticles
                ? newsArticles.ToList()
                : Array.Empty<DataAccessObjects.Entities.NewsArticle>();
        }
    }
}
