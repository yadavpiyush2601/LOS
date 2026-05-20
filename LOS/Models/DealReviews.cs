using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LOS.Models
{
    public class DealReviews
    {
        [Key]
        public int ReviewId { get; set; }

        [Required(ErrorMessage = "Deal Id is required")]
        public int LoanDealId { get; set; }
        public LoanDeals? LoanDeals { get; set; }

        [Required(ErrorMessage = "Officer Id is required")]
        public int OfficerId { get; set; }

        [ForeignKey("OfficerId")]
        public Customer? Officer { get; set; }

        public string? ReviewStatus { get; set; }
    }
}
