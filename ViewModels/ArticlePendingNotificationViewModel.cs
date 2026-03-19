namespace NguyenSinhNhatMVC.ViewModels
{
    public class ArticlePendingNotificationViewModel
    {
        public string ArticleId { get; set; } = string.Empty;

        public string ArticleTitle { get; set; } = string.Empty;

        public string AuthorName { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }

        public string ReviewUrl { get; set; } = string.Empty;
    }
}
