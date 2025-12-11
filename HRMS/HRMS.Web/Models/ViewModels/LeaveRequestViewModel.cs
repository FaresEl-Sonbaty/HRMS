using System.ComponentModel.DataAnnotations;

namespace HRMS.Web.Models.ViewModels
{
    public class LeaveRequestViewModel
    {
        [Required]
        [Display(Name = "Leave Type")]
        public string LeaveType { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Start Date")]
        public DateTime StartDate { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "End Date")]
        public DateTime EndDate { get; set; }

        [Required]
        [StringLength(500)]
        [Display(Name = "Reason")]
        public string Reason { get; set; }
    }
}