using DataAccessObjects.Entities;

namespace Repositories.Interfaces
{
    public interface INewsArticleRepository
    {
        List<NewsArticle> GetAllNewsArticles();
        List<NewsArticle> GetActiveNewsArticles();
        NewsArticle GetNewsArticleById(string id);
        List<NewsArticle> GetNewsArticlesByCategory(short categoryId, bool activeOnly = true);
        List<NewsArticle> GetNewsArticlesByAuthor(short authorId);
        List<NewsArticle> SearchNewsArticles(string searchTerm, bool activeOnly = true);
        List<NewsArticle> GetNewsArticlesByDateRange(DateTime startDate, DateTime endDate);
        bool AddNewsArticle(NewsArticle newsArticle, List<int>? tagIds = null);
        bool UpdateNewsArticle(NewsArticle newsArticle, List<int>? tagIds = null);
        bool DeleteNewsArticle(string id);
        bool CanUserModifyNews(string newsId, short userId, int userRole, int adminRole);
        bool ApproveNewsArticle(string newsId);
        List<NewsArticle> GetPendingNewsArticles();
    }
}