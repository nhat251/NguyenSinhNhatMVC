using System.ComponentModel.DataAnnotations;

namespace NguyenSinhNhatMVC.ViewModels
{
    public class NewsArticleViewModel
    {
        public string? NewsArticleId { get; set; }   // nullable

        [Required(ErrorMessage = "Title is required")]
        [StringLength(400)]
        public string NewsTitle { get; set; }

        [Required(ErrorMessage = "Headline is required")]
        [StringLength(150)]
        public string Headline { get; set; }

        [Required(ErrorMessage = "Content is required")]
        public string NewsContent { get; set; }

        [StringLength(400)]
        public string? NewsSource { get; set; }

        [Required(ErrorMessage = "Category is required")]
        public short CategoryId { get; set; }

        public bool NewsStatus { get; set; }

        public List<int> SelectedTagIds { get; set; } = new();

        public IFormFile? ImageFile { get; set; }    // nullable

        public string? ImageUrl { get; set; }        // nullable

        public DateTime? CreatedDate { get; set; }

        public short? CreatedById { get; set; }

        public string? CreatedByName { get; set; }   // nullable
    }
}