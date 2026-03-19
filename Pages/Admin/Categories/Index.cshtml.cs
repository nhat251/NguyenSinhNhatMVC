using Microsoft.AspNetCore.Mvc;
using NguyenSinhNhatMVC.Helpers;
using Services.Interfaces;

namespace NguyenSinhNhatMVC.Pages.Admin.Categories
{
    public class IndexModel : AppPageModel
    {
        private readonly ICategoryService _categoryService;

        public IndexModel(
            IConfiguration configuration,
            ICategoryService categoryService) : base(configuration)
        {
            _categoryService = categoryService;
        }

        [BindProperty(SupportsGet = true)]
        public string? SearchTerm { get; set; }

        [BindProperty(SupportsGet = true)]
        public int PageNumber { get; set; } = 1;

        public PaginatedList<DataAccessObjects.Entities.Category> Categories { get; private set; } =
            PaginatedList<DataAccessObjects.Entities.Category>.Create(Array.Empty<DataAccessObjects.Entities.Category>(), 1, 1);

        public IActionResult OnGet()
        {
            var guard = RequireStaffOrAdmin();
            if (guard != null)
            {
                return guard;
            }

            var categories = string.IsNullOrWhiteSpace(SearchTerm)
                ? _categoryService.GetAllCategories()
                : _categoryService.SearchCategories(SearchTerm);

            Categories = PaginatedList<DataAccessObjects.Entities.Category>.Create(categories, Math.Max(PageNumber, 1), 8);
            return Page();
        }

        public IActionResult OnPostDelete(short id)
        {
            var guard = RequireStaffOrAdmin();
            if (guard != null)
            {
                return guard;
            }

            if (!_categoryService.CanDeleteCategory(id))
            {
                SetError("Cannot delete this category because it still has child categories or news articles.");
                return RedirectToPage(new { SearchTerm, PageNumber });
            }

            _categoryService.DeleteCategory(id);
            SetSuccess("Category deleted successfully.");
            return RedirectToPage(new { SearchTerm, PageNumber });
        }
    }
}
