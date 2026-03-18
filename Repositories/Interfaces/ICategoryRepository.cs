using DataAccessObjects.Entities;

namespace Repositories.Interfaces
{
    public interface ICategoryRepository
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
        List<Category> GetRootCategories();
        List<Category> GetChildCategories(short parentId);
    }
}