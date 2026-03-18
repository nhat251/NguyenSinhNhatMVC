using DataAccessObjects.Entities;
using Repositories.Interfaces;
using DataAccessObjects.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Repositories.Implementations
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly FUNewsManagementDbContext _context;

        public CategoryRepository(FUNewsManagementDbContext context)
        {
            _context = context;
        }

        public List<Category> GetAllCategories()
            => _context.Categories
                .Include(c => c.NewsArticles)
                .Include(c => c.ParentCategory)
                .Include(c => c.InverseParentCategory)
                .ToList();

        public List<Category> GetActiveCategories()
            => _context.Categories
                .Where(c => c.IsActive == true)
                .Include(c => c.ParentCategory)
                .ToList();

        public Category GetCategoryById(short id)
            => _context.Categories
                .Include(c => c.ParentCategory)
                .Include(c => c.InverseParentCategory)
                .Include(c => c.NewsArticles)
                .FirstOrDefault(c => c.CategoryId == id);

        public List<Category> SearchCategories(string searchTerm)
            => _context.Categories
                .Where(c => c.CategoryName.Contains(searchTerm) ||
                           c.CategoryDesciption.Contains(searchTerm))
                .Include(c => c.ParentCategory)
                .ToList();

        public bool AddCategory(Category category)
        {
            try
            {
                _context.Categories.Add(category);
                _context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"AddCategory failed: {ex.Message} | {ex.InnerException?.Message}");
            }
        }

        public bool UpdateCategory(Category category)
        {
            try
            {
                // 1. Tìm đối tượng thực sự đang nằm trong DB
                var existing = _context.Categories.Find(category.CategoryId);
                if (existing == null) return false;

                // 2. Cập nhật từng trường một cách thủ công để tránh lỗi mất dữ liệu
                existing.CategoryName = category.CategoryName;
                existing.CategoryDesciption = category.CategoryDesciption;
                existing.ParentCategoryId = category.ParentCategoryId;
                existing.IsActive = category.IsActive;

                _context.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public bool DeleteCategory(short id)
        {
            try
            {
                var category = _context.Categories
                    .Include(c => c.NewsArticles)
                    .Include(c => c.InverseParentCategory)
                    .FirstOrDefault(c => c.CategoryId == id);

                if (category == null) return false;
                if (category.NewsArticles.Any()) return false;
                if (category.InverseParentCategory.Any()) return false;

                _context.Categories.Remove(category);
                _context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"DeleteCategory failed: {ex.Message}");
            }
        }

        public List<Category> GetCategoriesByParentId(short? parentId)
            => _context.Categories
                .Where(c => c.ParentCategoryId == parentId)
                .ToList();

        public bool CanDeleteCategory(short id)
        {
            var category = _context.Categories
                .Include(c => c.NewsArticles)
                .Include(c => c.InverseParentCategory)
                .FirstOrDefault(c => c.CategoryId == id);

            if (category == null) return false;
            return !category.NewsArticles.Any() && !category.InverseParentCategory.Any();
        }

        public List<Category> GetRootCategories()
            => GetCategoriesByParentId(null);

        public List<Category> GetChildCategories(short parentId)
            => GetCategoriesByParentId(parentId);
    }
}