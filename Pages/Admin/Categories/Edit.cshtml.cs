using Microsoft.AspNetCore.Mvc;
using NguyenSinhNhatMVC.ViewModels;
using Services.Interfaces;

namespace NguyenSinhNhatMVC.Pages.Admin.Categories
{
    public class EditModel : AppPageModel
    {
        private readonly ICategoryService _categoryService;

        public EditModel(
            IConfiguration configuration,
            ICategoryService categoryService) : base(configuration)
        {
            _categoryService = categoryService;
        }

        [BindProperty]
        public CategoryViewModel Input { get; set; } = new();

        public IReadOnlyList<DataAccessObjects.Entities.Category> ParentCategories { get; private set; } =
            Array.Empty<DataAccessObjects.Entities.Category>();

        public IActionResult OnGet(short id)
        {
            var guard = RequireStaffOrAdmin();
            if (guard != null)
            {
                return guard;
            }

            var category = _categoryService.GetCategoryById(id);
            if (category == null)
            {
                return RedirectToPage("/Admin/Categories/Index");
            }

            Input = new CategoryViewModel
            {
                CategoryId = category.CategoryId,
                CategoryName = category.CategoryName,
                CategoryDesciption = category.CategoryDesciption,
                ParentCategoryId = category.ParentCategoryId,
                IsActive = category.IsActive ?? true
            };

            LoadParents(id);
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
                LoadParents(Input.CategoryId);
                return Page();
            }

            _categoryService.UpdateCategory(new DataAccessObjects.Entities.Category
            {
                CategoryId = Input.CategoryId,
                CategoryName = Input.CategoryName,
                CategoryDesciption = Input.CategoryDesciption,
                ParentCategoryId = Input.ParentCategoryId,
                IsActive = Input.IsActive
            });

            SetSuccess("Category updated successfully.");
            return RedirectToPage("/Admin/Categories/Index");
        }

        private void LoadParents(short currentId)
        {
            ParentCategories = _categoryService.GetAllCategories()
                .Where(category => category.CategoryId != currentId)
                .ToList();
        }
    }
}
