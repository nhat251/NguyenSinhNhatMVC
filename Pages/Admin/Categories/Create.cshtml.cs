using Microsoft.AspNetCore.Mvc;
using NguyenSinhNhatMVC.ViewModels;
using Services.Interfaces;

namespace NguyenSinhNhatMVC.Pages.Admin.Categories
{
    public class CreateModel : AppPageModel
    {
        private readonly ICategoryService _categoryService;

        public CreateModel(
            IConfiguration configuration,
            ICategoryService categoryService) : base(configuration)
        {
            _categoryService = categoryService;
        }

        [BindProperty]
        public CategoryViewModel Input { get; set; } = new();

        public IReadOnlyList<DataAccessObjects.Entities.Category> ParentCategories { get; private set; } =
            Array.Empty<DataAccessObjects.Entities.Category>();

        public IActionResult OnGet()
        {
            var guard = RequireStaffOrAdmin();
            if (guard != null)
            {
                return guard;
            }

            LoadParents();
            Input.IsActive = true;
            return Page();
        }

        public IActionResult OnPost()
        {
            var guard = RequireStaffOrAdmin();
            if (guard != null)
            {
                return guard;
            }

            if (!ModelState.IsValid)
            {
                LoadParents();
                return Page();
            }

            _categoryService.AddCategory(new DataAccessObjects.Entities.Category
            {
                CategoryName = Input.CategoryName,
                CategoryDesciption = Input.CategoryDesciption,
                ParentCategoryId = Input.ParentCategoryId,
                IsActive = Input.IsActive
            });

            SetSuccess("Category created successfully.");
            return RedirectToPage("/Admin/Categories/Index");
        }

        private void LoadParents()
        {
            ParentCategories = _categoryService.GetAllCategories();
        }
    }
}
