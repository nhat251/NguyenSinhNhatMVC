using DataAccessObjects.Entities;
using Microsoft.AspNetCore.Mvc;
using Services.Implementations;
using Services.Interfaces;
using NguyenSinhNhatMVC.Helpers;
using NguyenSinhNhatMVC.ViewModels;

namespace NguyenSinhNhatMVC.Controllers
{
    public class NewsArticleController : BaseController
    {
        private readonly INewsArticleService _newsArticleService;
        private readonly ICategoryService _categoryService;
        private readonly ITagService _tagService;
        private readonly CloudinaryHelper _cloudinaryHelper;

        public NewsArticleController(INewsArticleService newsArticleService, ICategoryService categoryService, ITagService tagService, CloudinaryHelper cloudinaryHelper)
        {
            _newsArticleService = newsArticleService;
            _categoryService = categoryService;
            _tagService = tagService;
            _cloudinaryHelper = cloudinaryHelper;
        }

        // GET: NewsArticle/Manage
        [HttpGet]
        public IActionResult Manage()
        {
            if (!IsLoggedIn)
            {
                return RedirectToLogin();
            }

            if (!IsStaff && !IsAdmin)
            {
                return RedirectToUnauthorized();
            }

            var newsArticles = _newsArticleService.GetAllNewsArticles();
            return View(newsArticles);
        }

        // GET: NewsArticle/MyNews
        [HttpGet]
        public IActionResult MyNews()
        {
            if (!IsLoggedIn)
            {
                return RedirectToLogin();
            }

            if (!IsStaff)
            {
                return RedirectToUnauthorized();
            }

            var newsArticles = _newsArticleService.GetNewsArticlesByAuthor(CurrentUser.AccountId);
            return View(newsArticles);
        }

        // GET: NewsArticle/Create
        [HttpGet]

        public IActionResult Create()
        {
            if (!IsLoggedIn)
            {
                return RedirectToLogin();
            }

            if (!IsStaff && !IsAdmin)
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            ViewBag.Categories = _categoryService.GetActiveCategories();
            ViewBag.Tags = _tagService.GetAllTags();

            return PartialView("_CreateNewsModal");
        }

        // POST: NewsArticle/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(NewsArticleViewModel model)
        {

            if (!IsLoggedIn)
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            if (!IsStaff && !IsAdmin)
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            if (!ModelState.IsValid)
            {

                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();

                return Json(new { success = false,
                    message = string.Join(" | ", errors)
                });
            }

            try
            {
                // Upload image to Cloudinary if provided
                // POST Create - khi Cloudinary fail th� v?n t?o article du?c
                string? imageUrl = null;
                if (model.ImageFile != null)
                {
                    imageUrl = await _cloudinaryHelper.UploadImageAsync(model.ImageFile);
                    // imageUrl c� th? null n?u Cloudinary l?i - kh�ng sao, v?n ti?p t?c
                }

                var newsArticle = new NewsArticle
                {
                    NewsTitle = model.NewsTitle,
                    Headline = model.Headline,
                    NewsContent = model.NewsContent,
                    NewsSource = imageUrl ?? model.NewsSource,
                    CategoryId = model.CategoryId,
                    // Admin AccountId=0 ? null, Staff th� c� AccountId th?t
                    CreatedById = CurrentUser.AccountId,
                    CreatedDate = DateTime.Now,
                    NewsStatus = false
                };

                var result = _newsArticleService.AddNewsArticle(newsArticle, model.SelectedTagIds);
                if (result)
                {
                    return Json(new { success = true, message = "News article created successfully" });
                }
                else
                {
                    return Json(new { success = false, message = "Failed to create news nh�" });
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = ex.Message,
                    innerException = ex.InnerException?.Message,
                    stackTrace = ex.StackTrace
                });
            }
        }

        // GET: NewsArticle/Edit/{id}
        [HttpGet]
        public IActionResult Edit(string id)
        {
            if (!IsLoggedIn)
            {
                return RedirectToLogin();
            }

            if (!IsStaff && !IsAdmin)
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            var newsArticle = _newsArticleService.GetNewsArticleById(id);
            if (newsArticle == null)
            {
                return NotFound();
            }

            if (newsArticle.NewsStatus == true && newsArticle.UpdatedById == null)
            {
                return Json(new { success = false, message = "News article has already been approved and cannot be edited." });
            }

            // Check if user can modify this news
            if (!_newsArticleService.CanUserModifyNews(id, CurrentUser.AccountId, CurrentUser.AccountRole ?? 0, AdminRole))
            {
                return Json(new { success = false, message = "You cannot edit this news article" });
            }

            var model = new NewsArticleViewModel
            {
                NewsArticleId = newsArticle.NewsArticleId,
                NewsTitle = newsArticle.NewsTitle,
                Headline = newsArticle.Headline,
                NewsContent = newsArticle.NewsContent,
                NewsSource = newsArticle.NewsSource,
                CategoryId = newsArticle.CategoryId ?? 0,
                NewsStatus = newsArticle.NewsStatus ?? false,
                SelectedTagIds = newsArticle.Tags?.Select(t => t.TagId).ToList() ?? new List<int>()
            };

            ViewBag.Categories = _categoryService.GetActiveCategories();
            ViewBag.Tags = _tagService.GetAllTags();

            return PartialView("_EditNewsModal", model);
        }

        // POST: NewsArticle/Edit
        [HttpPost]
        //[ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(NewsArticleViewModel model)
        {
            if (!IsLoggedIn)
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            if (!IsStaff && !IsAdmin)
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            var existingArticle = _newsArticleService.GetNewsArticleById(model.NewsArticleId);
            if (existingArticle == null)
            {
                return Json(new { success = false, message = "Article not found" });
            }
            if (existingArticle.NewsStatus == true && existingArticle.UpdatedById == null)
            {
                return Json(new { success = false, message = "News article has already been approved and cannot be edited." });
            }

            // Check if user can modify this news
            if (!_newsArticleService.CanUserModifyNews(model.NewsArticleId, CurrentUser.AccountId, CurrentUser.AccountRole ?? 0, AdminRole))
            {
                return Json(new { success = false, message = "You cannot edit this news article" });
            }

            if (!ModelState.IsValid)
            {
                return Json(new { success = false, message = "Invalid data" });
            }

            try
            {
                // Upload new image if provided
                string imageUrl = model.NewsSource;
                if (model.ImageFile != null)
                {
                    imageUrl = await _cloudinaryHelper.UploadImageAsync(model.ImageFile);
                }

                // POST Edit - ��NG
                var newsArticle = new NewsArticle
                {
                    NewsArticleId = model.NewsArticleId,  // ? Ph?i c� ID d? update
                    NewsTitle = model.NewsTitle,
                    Headline = model.Headline,
                    NewsContent = model.NewsContent,
                    NewsSource = imageUrl ?? model.NewsSource,
                    CategoryId = model.CategoryId,
                    NewsStatus = model.NewsStatus,        // ? L?y t? form
                    UpdatedById = (CurrentUser.AccountId == 0) ? null : CurrentUser.AccountId, // ? UpdatedById
                    ModifiedDate = DateTime.Now           // ? ModifiedDate
                };

                var result = _newsArticleService.UpdateNewsArticle(newsArticle, model.SelectedTagIds);
                if (result)
                {
                    return Json(new { success = true, message = "News article updated successfully" });
                }
                else
                {
                    return Json(new { success = false, message = "Failed to update news article" });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // POST: NewsArticle/Delete/{id}
        [HttpPost]
        //[ValidateAntiForgeryToken]

        public IActionResult Delete(string id)
        {
            if (!IsLoggedIn)
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            if (!IsStaff && !IsAdmin)
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            var existingArticle = _newsArticleService.GetNewsArticleById(id);
            if (existingArticle == null)
            {
                return Json(new { success = false, message = "Article not found" });
            }
            if (existingArticle.NewsStatus == true && existingArticle.UpdatedById == null)
            {
                return Json(new { success = false, message = "News article has already been approved and cannot be deleted." });
            }

            // Check if user can modify this news
            if (!_newsArticleService.CanUserModifyNews(id, CurrentUser.AccountId, CurrentUser.AccountRole ?? 0, AdminRole))
            {
                return Json(new { success = false, message = "You cannot delete this news article" });
            }

            try
            {
                var result = _newsArticleService.DeleteNewsArticle(id);
                if (result)
                {
                    return Json(new { success = true, message = "News article deleted successfully" });
                }
                else
                {
                    return Json(new { success = false, message = "Failed to delete news article" });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // POST: NewsArticle/Approve/{id}
        [HttpPost]
        //[ValidateAntiForgeryToken]

        public IActionResult Approve(string id)
        {
            if (!IsLoggedIn)
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            if (!IsAdmin)
            {
                return Json(new { success = false, message = "Only admin can approve news articles" });
            }

            try
            {
                var result = _newsArticleService.ApproveNewsArticle(id);
                if (result)
                {
                    return Json(new { success = true, message = "News article approved successfully" });
                }
                else
                {
                    return Json(new { success = false, message = "Failed to approve news article" });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // GET: NewsArticle/Search
        [HttpGet]
        public IActionResult Search(string searchTerm)
        {
            if (!IsLoggedIn)
            {
                return RedirectToLogin();
            }

            if (!IsStaff && !IsAdmin)
            {
                return RedirectToUnauthorized();
            }

            var newsArticles = string.IsNullOrWhiteSpace(searchTerm)
                ? _newsArticleService.GetAllNewsArticles()
                : _newsArticleService.SearchNewsArticles(searchTerm, false);

            return PartialView("_NewsTablePartial", newsArticles);
        }



        [HttpGet]
        public IActionResult Filter(string status)
        {
            var articles = _newsArticleService.GetAllNewsArticles();
            if (status == "active") articles = articles.Where(n => n.NewsStatus == true).ToList();
            else if (status == "pending") articles = articles.Where(n => n.NewsStatus != true).ToList();
            return PartialView("_NewsTablePartial", articles);
        }
    }
}