using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using NguyenSinhNhatMVC.Helpers;
using NguyenSinhNhatMVC.Hubs;
using Services.Interfaces;

namespace NguyenSinhNhatMVC.Pages.News.Manage
{
    public class ReviewModel : AppPageModel
    {
        private readonly INewsArticleService _newsArticleService;
        private readonly IHubContext<EditorialNotificationHub> _hubContext;

        public ReviewModel(
            IConfiguration configuration,
            INewsArticleService newsArticleService,
            IHubContext<EditorialNotificationHub> hubContext) : base(configuration)
        {
            _newsArticleService = newsArticleService;
            _hubContext = hubContext;
        }

        public DataAccessObjects.Entities.NewsArticle? Article { get; private set; }

        public IActionResult OnGet(string id)
        {
            var guard = RequirePublisher();
            if (guard != null)
            {
                return guard;
            }

            Article = _newsArticleService.GetNewsArticleById(id);
            if (Article == null)
            {
                SetError("Article not found.");
                return RedirectToPage("/News/Manage/Index");
            }

            return Page();
        }

        public async Task<IActionResult> OnPostApprove(string id)
        {
            var guard = RequirePublisher();
            if (guard != null)
            {
                return guard;
            }

            var article = _newsArticleService.GetNewsArticleById(id);
            if (article == null)
            {
                SetError("Article not found.");
                return RedirectToPage("/News/Manage/Index");
            }

            if (article.NewsStatus == true)
            {
                SetSuccess("Article is already published.");
                return RedirectToPage(new { id });
            }

            if (_newsArticleService.ApproveNewsArticle(id))
            {
                await _hubContext.Clients
                    .Group(EditorialNotificationConstants.PublishReviewersGroup)
                    .SendAsync("ArticlePublished", new { ArticleId = id });

                SetSuccess("Article published successfully.");
            }
            else
            {
                SetError("Unable to publish this article.");
            }

            return RedirectToPage(new { id });
        }
    }
}
