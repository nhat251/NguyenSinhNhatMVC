using DataAccessObjects.Entities;

namespace Services.Interfaces
{
    public interface INewsArticleService
    {
        List<NewsArticle> GetAllNewsArticles();
        List<NewsArticle> GetActiveNewsArticles();
        NewsArticle GetNewsArticleById(string id);
        List<NewsArticle> GetNewsArticlesByCategory(short categoryId, bool activeOnly = true);
        List<NewsArticle> GetNewsArticlesByAuthor(short authorId);
        List<NewsArticle> SearchNewsArticles(string searchTerm, bool activeOnly = true);
        List<NewsArticle> GetNewsArticlesByDateRange(DateTime startDate, DateTime endDate);
        bool AddNewsArticle(NewsArticle newsArticle, List<int> tagIds);
        bool UpdateNewsArticle(NewsArticle newsArticle, List<int> tagIds);
        bool DeleteNewsArticle(string id);
        bool CanUserModifyNews(string newsId, short userId, int userRole, int adminRole);
        bool ValidateNewsArticle(NewsArticle newsArticle, out string errorMessage);
        string GenerateNewsArticleId();
        Dictionary<string, object> GetNewsStatisticsByDateRange(DateTime startDate, DateTime endDate);
        bool ApproveNewsArticle(string newsId);
        List<NewsArticle> GetPendingNewsArticles();
    }
}