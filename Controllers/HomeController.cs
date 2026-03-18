using Microsoft.AspNetCore.Mvc;
using Services.Implementations;
using Services.Interfaces;
using NguyenSinhNhatMVC.Helpers;

namespace NguyenSinhNhatMVC.Controllers
{
    public class HomeController : BaseController
    {
        private readonly INewsArticleService _newsArticleService;
        private readonly ICategoryService _categoryService;

        public HomeController(INewsArticleService newsArticleService, ICategoryService categoryService)
        {
            _newsArticleService = newsArticleService;
            _categoryService = categoryService;
        }

        // GET: Home/Index
        public IActionResult Index()
        {
            var newsArticles = _newsArticleService.GetActiveNewsArticles();
            return View(newsArticles);
        }

        // GET: Home/Detail/{id}
        public IActionResult Detail(string id)
        {
            var newsArticle = _newsArticleService.GetNewsArticleById(id);
            if (newsArticle == null)
            {
                var newsArticles = _newsArticleService.GetActiveNewsArticles();
                return RedirectToAction("Index", newsArticles);
            }

            // Only show active news
            if (newsArticle.NewsStatus != true)
            {
                var newsArticles = _newsArticleService.GetActiveNewsArticles();
                return RedirectToAction("Index", newsArticles);
            }

            return View(newsArticle);
        }

        // GET: Home/Category/{id}
        public IActionResult Category(short id)
        {
            var category = _categoryService.GetCategoryById(id);
            if (category == null)
            {
                return NotFound();
            }

            var newsArticles = _newsArticleService.GetNewsArticlesByCategory(id, !IsLoggedIn);

            ViewBag.CategoryName = category.CategoryName;
            ViewBag.CategoryPath = _categoryService.GetCategoryPath(id);

            return View("Index", newsArticles);
        }

        // GET: Home/Search
        public IActionResult Search(string searchTerm)
        {
            var newsArticles = _newsArticleService.SearchNewsArticles(searchTerm, !IsLoggedIn);

            ViewBag.SearchTerm = searchTerm;

            return View("Index", newsArticles);
        }

        // GET: Home/Unauthorized
        public IActionResult Unauthorized()
        {
            return View();
        }

        // GET: Home/Error
        public IActionResult Error()
        {
            return View();
        }
    }
}