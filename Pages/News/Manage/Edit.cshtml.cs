using DataAccessObjects.Entities;
using Microsoft.AspNetCore.Mvc;
using NguyenSinhNhatMVC.Helpers;
using NguyenSinhNhatMVC.ViewModels;
using Services.Interfaces;

namespace NguyenSinhNhatMVC.Pages.News.Manage
{
    public class EditModel : AppPageModel
    {
        private readonly INewsArticleService _newsArticleService;
        private readonly ICategoryService _categoryService;
        private readonly ITagService _tagService;
        private readonly CloudinaryHelper _cloudinaryHelper;

        public EditModel(
            IConfiguration configuration,
            INewsArticleService newsArticleService,
            ICategoryService categoryService,
            ITagService tagService,
            CloudinaryHelper cloudinaryHelper) : base(configuration)
        {
            _newsArticleService = newsArticleService;
            _categoryService = categoryService;
            _tagService = tagService;
            _cloudinaryHelper = cloudinaryHelper;
        }

        [BindProperty]
        public NewsArticleViewModel Input { get; set; } = new();

        public IReadOnlyList<Category> Categories { get; private set; } = Array.Empty<Category>();
        public IReadOnlyList<Tag> Tags { get; private set; } = Array.Empty<Tag>();

        public IActionResult OnGet(string id)
        {
            var guard = RequireStaffOrAdmin();
            if (guard != null)
            {
                return guard;
            }

            var article = _newsArticleService.GetNewsArticleById(id);
            if (article == null)
            {
                SetError("Article not found.");
                return RedirectToPage("/News/Manage/Index");
            }

            if (article.NewsStatus == true && article.UpdatedById == null)
            {
                SetError("Approved articles cannot be edited.");
                return RedirectToPage("/News/Manage/Index");
            }

            if (!_newsArticleService.CanUserModifyNews(id, CurrentUser!.AccountId, CurrentUser.AccountRole ?? 0, AdminRole))
            {
                return RedirectToPage("/Unauthorized");
            }

            Input = new NewsArticleViewModel
            {
                NewsArticleId = article.NewsArticleId,
                NewsTitle = article.NewsTitle ?? string.Empty,
                Headline = article.Headline,
                NewsContent = article.NewsContent ?? string.Empty,
                NewsSource = article.NewsSource,
                CategoryId = article.CategoryId ?? 0,
                NewsStatus = article.NewsStatus ?? false,
                SelectedTagIds = article.Tags.Select(tag => tag.TagId).ToList()
            };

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

            var existingArticle = _newsArticleService.GetNewsArticleById(Input.NewsArticleId!);
            if (existingArticle == null)
            {
                SetError("Article not found.");
                return RedirectToPage("/News/Manage/Index");
            }

            if (existingArticle.NewsStatus == true && existingArticle.UpdatedById == null)
            {
                SetError("Approved articles cannot be edited.");
                return RedirectToPage("/News/Manage/Index");
            }

            if (!_newsArticleService.CanUserModifyNews(Input.NewsArticleId!, CurrentUser!.AccountId, CurrentUser.AccountRole ?? 0, AdminRole))
            {
                return RedirectToPage("/Unauthorized");
            }

            var imageUrl = Input.NewsSource;
            if (Input.ImageFile != null)
            {
                imageUrl = await _cloudinaryHelper.UploadImageAsync(Input.ImageFile) ?? Input.NewsSource;
            }

            _newsArticleService.UpdateNewsArticle(new NewsArticle
            {
                NewsArticleId = Input.NewsArticleId!,
                NewsTitle = Input.NewsTitle,
                Headline = Input.Headline,
                NewsContent = Input.NewsContent,
                NewsSource = imageUrl,
                CategoryId = Input.CategoryId,
                NewsStatus = Input.NewsStatus,
                UpdatedById = CurrentUser.AccountId == 0 ? null : CurrentUser.AccountId,
                ModifiedDate = DateTime.Now
            }, Input.SelectedTagIds);

            SetSuccess("Article updated successfully.");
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
