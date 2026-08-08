using System.ComponentModel.DataAnnotations;

namespace VisitorPassMonitoringSystem.Models
{
    public class Visitor
    {
        public int Id { get; set; }

        [Display(Name = "Pass Number")]
        public string PassNumber { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        [Display(Name = "First Name")]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        [Display(Name = "Last Name")]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Company { get; set; } = string.Empty;

        [Phone]
        [Display(Name = "Contact Number")]
        public string ContactNumber { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Person To Visit")]
        public string PersonToVisit { get; set; } = string.Empty;

        public string Department { get; set; } = string.Empty;

        public string Purpose { get; set; } = string.Empty;

        [DataType(DataType.DateTime)]
        [Display(Name = "Entry Date & Time")]
        public DateTime EntryDateTime { get; set; }

        [DataType(DataType.DateTime)]
        [Display(Name = "Exit Date & Time")]
        public DateTime? ExitDateTime { get; set; }

        public string Status { get; set; } = string.Empty;

        [Display(Name = "Valid ID Presented")]
        public bool ValidIdPresented { get; set; }

        public string Notes { get; set; } = string.Empty;
    }
}