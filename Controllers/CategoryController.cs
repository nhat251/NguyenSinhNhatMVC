using DataAccessObjects.Entities;
using Microsoft.AspNetCore.Mvc;
using Services.Implementations;
using Services.Interfaces;
using NguyenSinhNhatMVC.ViewModels;

namespace NguyenSinhNhatMVC.Controllers
{
    public class CategoryController : BaseController
    {
        private readonly ICategoryService _categoryService;

        public CategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        // GET: Category/Manage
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

            var categories = _categoryService.GetAllCategories();
            return View(categories);
        }

        // GET: Category/Create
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

            ViewBag.ParentCategories = _categoryService.GetAllCategories();
            return PartialView("_CreateCategoryModal");
        }

        // POST: Category/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(CategoryViewModel model)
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
                return Json(new { success = false, message = "Invalid haha  " });
            }

            try
            {
                var category = new Category
                {
                    CategoryName = model.CategoryName,
                    CategoryDesciption = model.CategoryDesciption,
                    ParentCategoryId = model.ParentCategoryId,
                    IsActive = model.IsActive
                };

                var result = _categoryService.AddCategory(category);
                if (result)
                {
                    return Json(new { success = true, message = "Category created successfully" });
                }
                else
                {
                    return Json(new { success = false, message = "Failed to create category" });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // GET: Category/Edit/{id}
        [HttpGet]
        public IActionResult Edit(short id)
        {
            if (!IsLoggedIn)
            {
                return RedirectToLogin();
            }

            if (!IsStaff && !IsAdmin)
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            var category = _categoryService.GetCategoryById(id);
            if (category == null)
            {
                return NotFound();
            }

            var model = new CategoryViewModel
            {
                CategoryId = category.CategoryId,
                CategoryName = category.CategoryName,
                CategoryDesciption = category.CategoryDesciption,
                ParentCategoryId = category.ParentCategoryId,
                IsActive = category.IsActive ?? true
            };

            ViewBag.ParentCategories = _categoryService.GetAllCategories()
                .Where(c => c.CategoryId != id).ToList();

            return PartialView("_EditCategoryModal", model);
        }

        // POST: Category/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(CategoryViewModel model)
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
                var errors = ModelState
                    .Where(x => x.Value.Errors.Any())
                    .Select(x => $"{x.Key}: {string.Join(", ", x.Value.Errors.Select(e => e.ErrorMessage))}")
                    .ToList();

                return Json(new { success = false, message = string.Join(" | ", errors) });
            }

            try
            {
                var category = new Category
                {
                    CategoryId = model.CategoryId,
                    CategoryName = model.CategoryName,
                    CategoryDesciption = model.CategoryDesciption,
                    ParentCategoryId = model.ParentCategoryId,
                    IsActive = model.IsActive
                };

                var result = _categoryService.UpdateCategory(category);
                if (result)
                {
                    return Json(new { success = true, message = "Category updated successfully" });
                }
                else
                {
                    return Json(new { success = false, message = "Failed to update category" });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // POST: Category/Delete/{id}
        [HttpPost]
        public IActionResult Delete(short id)
        {
            if (!IsLoggedIn)
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            if (!IsStaff && !IsAdmin)
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            try
            {
                if (!_categoryService.CanDeleteCategory(id))
                {
                    return Json(new { success = false, message = "Cannot delete category. It has news articles or child categories." });
                }

                var result = _categoryService.DeleteCategory(id);
                if (result)
                {
                    return Json(new { success = true, message = "Category deleted successfully" });
                }
                else
                {
                    return Json(new { success = false, message = "Failed to delete category" });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // GET: Category/Search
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

            var categories = string.IsNullOrWhiteSpace(searchTerm)
                ? _categoryService.GetAllCategories()
                : _categoryService.SearchCategories(searchTerm);

            return PartialView("_CategoryTablePartial", categories);
        }
    }
}