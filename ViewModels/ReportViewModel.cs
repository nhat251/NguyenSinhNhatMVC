using System.ComponentModel.DataAnnotations;

namespace NguyenSinhNhatMVC.ViewModels
{
    public class ReportViewModel
    {
        [Required(ErrorMessage = "Start date is required")]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }

        [Required(ErrorMessage = "End date is required")]
        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; }

        public Dictionary<string, object> Statistics { get; set; }
    }
}