using DataAccessObjects.Entities;
using Repositories.Interfaces;
using DataAccessObjects.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Repositories.Implementations
{
    public class NewsArticleRepository : INewsArticleRepository
    {
        private readonly FUNewsManagementDbContext _context;

        public NewsArticleRepository(FUNewsManagementDbContext context)
        {
            _context = context;
        }

        public List<NewsArticle> GetAllNewsArticles()
            => _context.NewsArticles
                .Include(n => n.Category)
                .Include(n => n.CreatedBy)
                .Include(n => n.Tags)
                .OrderByDescending(n => n.CreatedDate)
                .ToList();

        public List<NewsArticle> GetActiveNewsArticles()
            => _context.NewsArticles
                .Where(n => n.NewsStatus == true)
                .Include(n => n.Category)
                .Include(n => n.CreatedBy)
                .Include(n => n.Tags)
                .OrderByDescending(n => n.CreatedDate)
                .ToList();

        public NewsArticle GetNewsArticleById(string id)
            => _context.NewsArticles
                .Include(n => n.Category)
                .Include(n => n.CreatedBy)
                .Include(n => n.Tags)
                .FirstOrDefault(n => n.NewsArticleId == id);

        public List<NewsArticle> GetNewsArticlesByCategory(short categoryId, bool activeOnly = true)
        {
            var query = _context.NewsArticles.Where(n => n.CategoryId == categoryId);
            if (activeOnly) query = query.Where(n => n.NewsStatus == true);
            return query
                .Include(n => n.Category)
                .Include(n => n.CreatedBy)
                .Include(n => n.Tags)
                .OrderByDescending(n => n.CreatedDate)
                .ToList();
        }

        public List<NewsArticle> GetNewsArticlesByAuthor(short authorId)
            => _context.NewsArticles
                .Where(n => n.CreatedById == authorId)
                .Include(n => n.Category)
                .Include(n => n.CreatedBy)
                .Include(n => n.Tags)
                .OrderByDescending(n => n.CreatedDate)
                .ToList();


        public List<NewsArticle> SearchNewsArticles(string searchTerm, bool activeOnly = true)
        {
            var query = _context.NewsArticles
                .Where(n => n.NewsTitle.Contains(searchTerm) ||
                           n.Headline.Contains(searchTerm) ||
                           n.NewsContent.Contains(searchTerm));
            if (activeOnly) query = query.Where(n => n.NewsStatus == true);
            return query
                .Include(n => n.Category)
                .Include(n => n.CreatedBy)
                .Include(n => n.Tags)
                .OrderByDescending(n => n.CreatedDate)
                .ToList();
        }

        public List<NewsArticle> GetNewsArticlesByDateRange(DateTime startDate, DateTime endDate)
            => _context.NewsArticles
                .Where(n => n.CreatedDate >= startDate && n.CreatedDate <= endDate)
                .Include(n => n.Category)
                .Include(n => n.CreatedBy)
                .Include(n => n.Tags)
                .OrderByDescending(n => n.CreatedDate)
                .ToList();

        public bool AddNewsArticle(NewsArticle newsArticle, List<int>? tagIds = null)
        {
            try
            {
                newsArticle.Tags = new List<Tag>();

                _context.NewsArticles.Add(newsArticle);
                _context.SaveChanges();

                if (tagIds != null && tagIds.Any())
                {
                    var saved = _context.NewsArticles
                        .Include(n => n.Tags)
                        .First(n => n.NewsArticleId == newsArticle.NewsArticleId);

                    var tags = _context.Tags
                        .Where(t => tagIds.Contains(t.TagId))
                        .ToList();

                    foreach (var tag in tags)
                        saved.Tags.Add(tag);

                    _context.SaveChanges();
                }

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"AddNewsArticle failed: {ex.Message} | {ex.InnerException?.Message} | {ex.InnerException?.InnerException?.Message}");
            }
        }

        public bool UpdateNewsArticle(NewsArticle newsArticle, List<int>? tagIds = null)
        {
            try
            {
                var existing = _context.NewsArticles
                    .Include(n => n.Tags)
                    .FirstOrDefault(n => n.NewsArticleId == newsArticle.NewsArticleId);

                if (existing == null) return false;

                existing.NewsTitle = newsArticle.NewsTitle;
                existing.Headline = newsArticle.Headline;
                existing.NewsContent = newsArticle.NewsContent;
                existing.NewsSource = newsArticle.NewsSource;
                existing.CategoryId = newsArticle.CategoryId;
                existing.NewsStatus = newsArticle.NewsStatus;
                existing.UpdatedById = newsArticle.UpdatedById == 0 ? null : newsArticle.UpdatedById;
                existing.ModifiedDate = DateTime.Now;

                existing.Tags.Clear();
                if (tagIds != null && tagIds.Any())
                {
                    var tags = _context.Tags
                        .Where(t => tagIds.Contains(t.TagId))
                        .ToList();
                    foreach (var tag in tags)
                        existing.Tags.Add(tag);
                }

                _context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"UpdateNewsArticle failed: {ex.Message} | {ex.InnerException?.Message}");
            }
        }

        public bool DeleteNewsArticle(string id)
        {
            try
            {
                var newsArticle = _context.NewsArticles
                    .Include(n => n.Tags)
                    .FirstOrDefault(n => n.NewsArticleId == id);

                if (newsArticle == null)
                    return false;

                newsArticle.Tags.Clear();

                _context.NewsArticles.Remove(newsArticle);
                _context.SaveChanges();

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"DeleteNewsArticle failed: {ex.Message} | Inner: {ex.InnerException?.Message}");
            }
        }

        public bool CanUserModifyNews(string newsId, short userId, int userRole, int adminRole)
        {
            var news = GetNewsArticleById(newsId);
            if (news == null) return false;
            if (userRole == adminRole) return true;
            if (news.CreatedById == userId)
                return news.NewsStatus != true;
            return false;
        }

        public bool ApproveNewsArticle(string newsId)
        {
            var news = GetNewsArticleById(newsId);
            if (news == null) return false;

            news.NewsStatus = true;
            news.ModifiedDate = DateTime.Now;

            var currentTagIds = news.Tags.Select(t => t.TagId).ToList();

            return UpdateNewsArticle(news, currentTagIds);
        }

        public List<NewsArticle> GetPendingNewsArticles()
            => GetAllNewsArticles().Where(n => n.NewsStatus != true).ToList();
    }
}