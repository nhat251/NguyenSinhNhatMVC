using DataAccessObjects.Entities;

namespace Services.Interfaces
{
    public interface ICategoryService
    {
        List<Category> GetAllCategories();
        List<Category> GetActiveCategories();
        Category GetCategoryById(short id);
        List<Category> SearchCategories(string searchTerm);
        bool AddCategory(Category category);
        bool UpdateCategory(Category category);
        bool DeleteCategory(short id);
        List<Category> GetCategoriesByParentId(short? parentId);
        bool CanDeleteCategory(short id);
        List<Category> GetCategoryHierarchy();
        bool ValidateCategory(Category category, out string errorMessage);
        string GetCategoryPath(short categoryId);
        List<Category> GetRootCategories();
        List<Category> GetChildCategories(short parentId);
        int GetCategoryLevel(short categoryId);
    }
}