using DataAccessObjects.Entities;
using Repositories.Implementations;
using Repositories.Interfaces;
using Services.Interfaces;

namespace Services.Implementations
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;



        public CategoryService(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public List<Category> GetAllCategories()
            => _categoryRepository.GetAllCategories();

        public List<Category> GetActiveCategories()
            => _categoryRepository.GetActiveCategories();

        public Category GetCategoryById(short id)
            => _categoryRepository.GetCategoryById(id);

        public List<Category> SearchCategories(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return GetAllCategories();

            return _categoryRepository.SearchCategories(searchTerm);
        }

        public bool AddCategory(Category category)
        {
            if (!ValidateCategory(category, out string errorMessage))
                throw new Exception(errorMessage);

            return _categoryRepository.AddCategory(category);
        }

        public bool UpdateCategory(Category category)
        {
            if (!ValidateCategory(category, out string errorMessage))
                throw new Exception(errorMessage);

            return _categoryRepository.UpdateCategory(category);
        }

        public bool DeleteCategory(short id)
        {
            if (!CanDeleteCategory(id))
                throw new Exception("Cannot delete category. It has news articles or child categories.");

            return _categoryRepository.DeleteCategory(id);
        }

        public List<Category> GetCategoriesByParentId(short? parentId)
            => _categoryRepository.GetCategoriesByParentId(parentId);

        public bool CanDeleteCategory(short id)
            => _categoryRepository.CanDeleteCategory(id);

        public List<Category> GetRootCategories()
            => _categoryRepository.GetRootCategories();

        public List<Category> GetChildCategories(short parentId)
            => _categoryRepository.GetChildCategories(parentId);

        public List<Category> GetCategoryHierarchy()
        {
            var allCategories = GetAllCategories();
            return BuildCategoryTree(allCategories, null);
        }

        private List<Category> BuildCategoryTree(List<Category> allCategories, short? parentId)
        {
            return allCategories
                .Where(c => c.ParentCategoryId == parentId)
                .Select(c => new Category
                {
                    CategoryId = c.CategoryId,
                    CategoryName = c.CategoryName,
                    CategoryDesciption = c.CategoryDesciption,
                    ParentCategoryId = c.ParentCategoryId,
                    IsActive = c.IsActive,
                    InverseParentCategory = BuildCategoryTree(allCategories, c.CategoryId)
                })
                .ToList();
        }

        public string GetCategoryPath(short categoryId)
        {
            var category = GetCategoryById(categoryId);
            if (category == null) return string.Empty;

            var path = new List<string> { category.CategoryName };
            var currentCategory = category;

            while (currentCategory.ParentCategoryId.HasValue)
            {
                currentCategory = GetCategoryById(currentCategory.ParentCategoryId.Value);
                if (currentCategory != null)
                    path.Insert(0, currentCategory.CategoryName);
                else
                    break;
            }

            return string.Join(" > ", path);
        }

        public int GetCategoryLevel(short categoryId)
        {
            var category = GetCategoryById(categoryId);
            if (category == null) return 0;

            int level = 1;
            var currentCategory = category;

            while (currentCategory.ParentCategoryId.HasValue)
            {
                currentCategory = GetCategoryById(currentCategory.ParentCategoryId.Value);
                if (currentCategory != null)
                    level++;
                else
                    break;
            }

            return level;
        }

        public bool ValidateCategory(Category category, out string errorMessage)
        {
            errorMessage = string.Empty;

            // Validate Category Name
            if (string.IsNullOrWhiteSpace(category.CategoryName))
            {
                errorMessage = "Category name is required.";
                return false;
            }

            if (category.CategoryName.Length > 100)
            {
                errorMessage = "Category name cannot exceed 100 characters.";
                return false;
            }

            // Validate Description
            if (string.IsNullOrWhiteSpace(category.CategoryDesciption))
            {
                errorMessage = "Category description is required.";
                return false;
            }

            if (category.CategoryDesciption.Length > 250)
            {
                errorMessage = "Category description cannot exceed 250 characters.";
                return false;
            }

            // Validate Parent Category (prevent circular reference)
            if (category.ParentCategoryId.HasValue)
            {
                // Chỉ check self-reference nếu CategoryId != 0 (đang edit, không phải tạo mới)
                if (category.CategoryId != 0 && category.ParentCategoryId == category.CategoryId)
                {
                    errorMessage = "Category cannot be its own parent.";
                    return false;
                }

                var parentCategory = GetCategoryById(category.ParentCategoryId.Value);
                if (parentCategory == null)
                {
                    errorMessage = "Parent category does not exist.";
                    return false;
                }

                // Chỉ check circular reference khi đang EDIT (CategoryId != 0)
                if (category.CategoryId != 0 &&
                    IsCircularReference(category.CategoryId, category.ParentCategoryId.Value))
                {
                    errorMessage = "Circular reference detected. Cannot set this parent category.";
                    return false;
                }
            }

            return true;
        }
        private bool IsCircularReference(short categoryId, short parentId)
        {
            // categoryId = 0 nghĩa là category mới, không thể có circular reference
            if (categoryId == 0) return false;

            var visited = new HashSet<short>();
            var currentId = parentId;

            while (currentId != 0)
            {
                if (currentId == categoryId)
                    return true;

                if (visited.Contains(currentId))
                    return true;

                visited.Add(currentId);

                var category = GetCategoryById(currentId);
                if (category?.ParentCategoryId == null)
                    break;

                currentId = category.ParentCategoryId.Value;
            }

            return false;
        }
    }
}