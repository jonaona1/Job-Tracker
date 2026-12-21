using System.ComponentModel.DataAnnotations;

namespace Web.JobTracker.Models
{
    public enum AppStatus
    {
        Applied,
        Interview,
        Offer,
        Rejected
    }

    public class JobApplication
    {
        public int Id { get; set; }

        public string? UserId { get; set; }

        [Required(ErrorMessage = "Company name is required")]
        [StringLength(100)]
        [Display(Name = "Company")]
        public string Company { get; set; } = string.Empty;

        [Required(ErrorMessage = "Role is required")]
        [StringLength(100)]
        [Display(Name = "Role / Position")]
        public string Role { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Status")]
        public AppStatus Status { get; set; } = AppStatus.Applied;

        [Required(ErrorMessage = "Date applied is required")]
        [DataType(DataType.Date)]
        [Display(Name = "Date Applied")]
        public DateTime DateApplied { get; set; } = DateTime.Today;

        [StringLength(500)]
        [Display(Name = "Notes")]
        public string? Notes { get; set; }

        [StringLength(200)]
        [Display(Name = "Job URL")]
        public string? JobUrl { get; set; }
    }
}