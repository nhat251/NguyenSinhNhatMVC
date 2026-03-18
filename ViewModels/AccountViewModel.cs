using System.ComponentModel.DataAnnotations;

namespace NguyenSinhNhatMVC.ViewModels
{
    public class AccountViewModel
    {
        public short AccountId { get; set; }

        [Required(ErrorMessage = "Name is required")]
        [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters")]
        public string AccountName { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        [StringLength(70, ErrorMessage = "Email cannot exceed 70 characters")]
        public string AccountEmail { get; set; }

        [Required(ErrorMessage = "Password is required")]
        [DataType(DataType.Password)]
        public string AccountPassword { get; set; }

        [Required(ErrorMessage = "Role is required")]
        public int AccountRole { get; set; }

        public string ?RoleName { get; set; }
    }
}