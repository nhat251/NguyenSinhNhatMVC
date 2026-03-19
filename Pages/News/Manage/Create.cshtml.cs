using DataAccessObjects.Entities;
using Microsoft.AspNetCore.SignalR;
using Microsoft.AspNetCore.Mvc;
using NguyenSinhNhatMVC.Helpers;
using NguyenSinhNhatMVC.Hubs;
using NguyenSinhNhatMVC.ViewModels;
using Services.Interfaces;

namespace NguyenSinhNhatMVC.Pages.News.Manage
{
    public class CreateModel : AppPageModel
    {
        private readonly INewsArticleService _newsArticleService;
        private readonly ICategoryService _categoryService;
        private readonly ITagService _tagService;
        private readonly CloudinaryHelper _cloudinaryHelper;
        private readonly IHubContext<EditorialNotificationHub> _hubContext;

        public CreateModel(
            IConfiguration configuration,
            INewsArticleService newsArticleService,
            ICategoryService categoryService,
            ITagService tagService,
            CloudinaryHelper cloudinaryHelper,
            IHubContext<EditorialNotificationHub> hubContext) : base(configuration)
        {
            _newsArticleService = newsArticleService;
            _categoryService = categoryService;
            _tagService = tagService;
            _cloudinaryHelper = cloudinaryHelper;
            _hubContext = hubContext;
        }

        [BindProperty]
        public NewsArticleViewModel Input { get; set; } = new();

        public IReadOnlyList<Category> Categories { get; private set; } = Array.Empty<Category>();
        public IReadOnlyList<Tag> Tags { get; private set; } = Array.Empty<Tag>();

        public IActionResult OnGet()
        {
            var guard = RequireStaffOrAdmin();
            if (guard != null)
            {
                return guard;
            }

            LoadOptions();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var guard = RequireStaffOrAdmin();
            if (guard != null)
            {
                return guard;
            }

            ValidateCategory();
            if (!ModelState.IsValid)
            {
                LoadOptions();
                return Page();
            }

            string? imageUrl = null;
            if (Input.ImageFile != null)
            {
                imageUrl = await _cloudinaryHelper.UploadImageAsync(Input.ImageFile);
            }

            var newsArticle = new NewsArticle
            {
                NewsTitle = Input.NewsTitle,
                Headline = Input.Headline,
                NewsContent = Input.NewsContent,
                NewsSource = imageUrl ?? Input.NewsSource,
                CategoryId = Input.CategoryId,
                CreatedById = CurrentUser!.AccountId,
                CreatedDate = DateTime.Now,
                NewsStatus = false
            };

            var created = _newsArticleService.AddNewsArticle(newsArticle, Input.SelectedTagIds);
            if (!created)
            {
                SetError("Unable to create this article.");
                LoadOptions();
                return Page();
            }

            await _hubContext.Clients
                .Group(EditorialNotificationConstants.PublishReviewersGroup)
                .SendAsync("ArticlePending", new ArticlePendingNotificationViewModel
                {
                    ArticleId = newsArticle.NewsArticleId ?? string.Empty,
                    ArticleTitle = newsArticle.NewsTitle ?? "Untitled article",
                    AuthorName = CurrentUser.AccountName ?? CurrentUser.AccountEmail ?? "Unknown author",
                    CreatedAt = newsArticle.CreatedDate ?? DateTime.Now,
                    ReviewUrl = Url.Page("/News/Manage/Review", values: new { id = newsArticle.NewsArticleId }) ?? $"/news/manage/review/{newsArticle.NewsArticleId}"
                });

            SetSuccess("Article created and sent to the publish queue.");
            return RedirectToPage("/News/Manage/Index");
        }

        private void LoadOptions()
        {
            Categories = _categoryService.GetActiveCategories();
            Tags = _tagService.GetAllTags();
        }

        private void ValidateCategory()
        {
            if (Input.CategoryId <= 0)
            {
                ModelState.AddModelError("Input.CategoryId", "Category is required.");
            }
        }
    }
}
