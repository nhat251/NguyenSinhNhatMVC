using DataAccessObjects.Entities;
using Repositories.Implementations;
using Repositories.Interfaces;
using Services.Interfaces;

namespace Services.Implementations
{
    public class NewsArticleService : INewsArticleService
    {
        private readonly INewsArticleRepository _newsArticleRepository;
        private readonly ITagRepository _tagRepository;



        public NewsArticleService(INewsArticleRepository newsArticleRepository, ITagRepository tagRepository)
        {
            _newsArticleRepository = newsArticleRepository;
            _tagRepository = tagRepository;
        }

        public List<NewsArticle> GetAllNewsArticles()
            => _newsArticleRepository.GetAllNewsArticles();

        public List<NewsArticle> GetActiveNewsArticles()
            => _newsArticleRepository.GetActiveNewsArticles();

        public NewsArticle GetNewsArticleById(string id)
            => _newsArticleRepository.GetNewsArticleById(id);

        public List<NewsArticle> GetNewsArticlesByCategory(short categoryId, bool activeOnly = true)
            => _newsArticleRepository.GetNewsArticlesByCategory(categoryId, activeOnly);

        public List<NewsArticle> GetNewsArticlesByAuthor(short authorId)
            => _newsArticleRepository.GetNewsArticlesByAuthor(authorId);

        public List<NewsArticle> SearchNewsArticles(string searchTerm, bool activeOnly = true)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return activeOnly ? GetActiveNewsArticles() : GetAllNewsArticles();

            return _newsArticleRepository.SearchNewsArticles(searchTerm, activeOnly);
        }

        public List<NewsArticle> GetNewsArticlesByDateRange(DateTime startDate, DateTime endDate)
            => _newsArticleRepository.GetNewsArticlesByDateRange(startDate, endDate);

        public bool AddNewsArticle(NewsArticle newsArticle, List<int> tagIds)
        {
            if (!ValidateNewsArticle(newsArticle, out string errorMessage))
                throw new Exception(errorMessage);

            newsArticle.CreatedDate = DateTime.Now;
            newsArticle.NewsArticleId = GenerateNewsArticleId();
            newsArticle.NewsStatus = false;
            newsArticle.Tags = new List<Tag>(); // CLEAR - không attach tags ở đây

            // Truyền tagIds xuống DAO xử lý
            return _newsArticleRepository.AddNewsArticle(newsArticle, tagIds);
        }

        public bool UpdateNewsArticle(NewsArticle newsArticle, List<int> tagIds)
        {
            if (!ValidateNewsArticle(newsArticle, out string errorMessage))
                throw new Exception(errorMessage);

            newsArticle.ModifiedDate = DateTime.Now;
            newsArticle.Tags = new List<Tag>(); // CLEAR

            return _newsArticleRepository.UpdateNewsArticle(newsArticle, tagIds);
        }
        public bool DeleteNewsArticle(string id)
            => _newsArticleRepository.DeleteNewsArticle(id);

        public bool CanUserModifyNews(string newsId, short userId, int userRole, int adminRole)
            => _newsArticleRepository.CanUserModifyNews(newsId, userId, userRole, adminRole);

        public bool ApproveNewsArticle(string newsId)
            => _newsArticleRepository.ApproveNewsArticle(newsId);

        public List<NewsArticle> GetPendingNewsArticles()
            => _newsArticleRepository.GetPendingNewsArticles();

        public string GenerateNewsArticleId()
        {
            var allNews = GetAllNewsArticles();
            if (!allNews.Any())
                return "1";

            // Find the highest numeric ID
            var maxId = allNews
                .Select(n => int.TryParse(n.NewsArticleId, out int id) ? id : 0)
                .DefaultIfEmpty(0)
                .Max();

            return (maxId + 1).ToString();
        }

        public Dictionary<string, object> GetNewsStatisticsByDateRange(DateTime startDate, DateTime endDate)
        {
            var newsArticles = GetNewsArticlesByDateRange(startDate, endDate)
                .OrderByDescending(n => n.CreatedDate)
                .ToList();

            var categoryStats = newsArticles
                .GroupBy(n => n.Category?.CategoryName ?? "Uncategorized")
                .ToDictionary(g => g.Key, g => g.Count())
                .ToList()
                .OrderByDescending(x => x.Value)
                .ToList();

            var authorStats = newsArticles
                .GroupBy(n => n.CreatedBy?.AccountName ?? "Unknown")
                .ToDictionary(g => g.Key, g => g.Count())
                .ToList()
                .OrderByDescending(x => x.Value)
                .ToList();

            return new Dictionary<string, object>
            {
                { "TotalArticles", newsArticles.Count },
                { "ActiveArticles", newsArticles.Count(n => n.NewsStatus == true) },
                { "InactiveArticles", newsArticles.Count(n => n.NewsStatus != true) },
                { "UniqueCategories", newsArticles.Select(n => n.CategoryId).Distinct().Count() },
                { "UniqueAuthors", newsArticles.Select(n => n.CreatedById).Distinct().Count() },
                { "CategoryStatistics", categoryStats },
                { "AuthorStatistics", authorStats },
                { "NewsArticles", newsArticles }
            };
        }

        public bool ValidateNewsArticle(NewsArticle newsArticle, out string errorMessage)
        {
            errorMessage = string.Empty;

            // Validate News Title
            if (string.IsNullOrWhiteSpace(newsArticle.NewsTitle))
            {
                errorMessage = "News title is required.";
                return false;
            }

            if (newsArticle.NewsTitle.Length > 400)
            {
                errorMessage = "News title cannot exceed 400 characters.";
                return false;
            }

            // Validate Headline
            if (string.IsNullOrWhiteSpace(newsArticle.Headline))
            {
                errorMessage = "Headline is required.";
                return false;
            }

            if (newsArticle.Headline.Length > 150)
            {
                errorMessage = "Headline cannot exceed 150 characters.";
                return false;
            }

            // Validate News Content
            if (string.IsNullOrWhiteSpace(newsArticle.NewsContent))
            {
                errorMessage = "News content is required.";
                return false;
            }

         

            // Validate News Source
            if (!string.IsNullOrWhiteSpace(newsArticle.NewsSource) && newsArticle.NewsSource.Length > 400)
            {
                errorMessage = "News source cannot exceed 400 characters.";
                return false;
            }

            // Validate Category
            if (!newsArticle.CategoryId.HasValue)
            {
                errorMessage = "Category is required.";
                return false;
            }

          
            return true;
        }
    }
}