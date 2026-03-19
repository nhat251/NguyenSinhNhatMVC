using DataAccessObjects.Entities;
using Microsoft.AspNetCore.Mvc;
using NguyenSinhNhatMVC.Helpers;
using Services.Interfaces;

namespace NguyenSinhNhatMVC.Pages
{
    public class IndexModel : AppPageModel
    {
        private readonly INewsArticleService _newsArticleService;
        private readonly ICategoryService _categoryService;

        public IndexModel(
            IConfiguration configuration,
            INewsArticleService newsArticleService,
            ICategoryService categoryService) : base(configuration)
        {
            _newsArticleService = newsArticleService;
            _categoryService = categoryService;
        }

        [BindProperty(SupportsGet = true)]
        public string? SearchTerm { get; set; }

        [BindProperty(SupportsGet = true)]
        public short? CategoryId { get; set; }

        [BindProperty(SupportsGet = true)]
        public int PageNumber { get; set; } = 1;

        public IReadOnlyList<Category> Categories { get; private set; } = Array.Empty<Category>();

        public PaginatedList<NewsArticle> Articles { get; private set; } =
            PaginatedList<NewsArticle>.Create(Array.Empty<NewsArticle>(), 1, 1);

        public string PageHeading { get; private set; } = "A cleaner newsroom for campus updates.";

        public string PageSubheading { get; private set; } =
            "Browse active articles, discover trending categories, and keep the whole editorial flow in one place.";

        public void OnGet()
        {
            Categories = _categoryService.GetActiveCategories();

            IEnumerable<NewsArticle> articles = _newsArticleService.GetActiveNewsArticles();

            if (CategoryId.HasValue)
            {
                articles = _newsArticleService.GetNewsArticlesByCategory(CategoryId.Value, !IsLoggedIn);
                var category = _categoryService.GetCategoryById(CategoryId.Value);
                if (category != null)
                {
                    PageHeading = category.CategoryName;
                    PageSubheading = _categoryService.GetCategoryPath(category.CategoryId);
                }
            }
            else if (!string.IsNullOrWhiteSpace(SearchTerm))
            {
                articles = _newsArticleService.SearchNewsArticles(SearchTerm, !IsLoggedIn);
                PageHeading = $"Results for \"{SearchTerm}\"";
                PageSubheading = $"Found {articles.Count()} matching articles.";
            }

            Articles = PaginatedList<NewsArticle>.Create(articles, Math.Max(PageNumber, 1), 6);
        }
    }
}
