using System.ComponentModel.DataAnnotations;

namespace NguyenSinhNhatMVC.ViewModels
{
    public class ProfileViewModel
    {
        public short AccountId { get; set; }

        [Required(ErrorMessage = "Full name is required.")]
        [StringLength(100, ErrorMessage = "Full name cannot exceed 100 characters.")]
        public string AccountName { get; set; } = string.Empty;

        public string AccountEmail { get; set; } = string.Empty;

        public int AccountRole { get; set; }

        public string RoleName { get; set; } = string.Empty;

        [DataType(DataType.Password)]
        [StringLength(70, ErrorMessage = "Password cannot exceed 70 characters.")]
        public string? NewPassword { get; set; }
    }
}
