using System.ComponentModel.DataAnnotations;

namespace NguyenSinhNhatMVC.ViewModels
{
    public class CategoryViewModel
    {
        public short CategoryId { get; set; }

        [Required(ErrorMessage = "Category name is required")]
        [StringLength(100)]
        public string CategoryName { get; set; }

        [Required(ErrorMessage = "Description is required")]
        [StringLength(250)]
        public string CategoryDesciption { get; set; }

        public short? ParentCategoryId { get; set; }

        public bool IsActive { get; set; }

        public string? ParentCategoryName { get; set; } // ? THÊM ? VÀO
    }
}