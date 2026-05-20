using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LOS.Models
{
    public class LoanDeals
    {
        [Key]
        public int LoanDealId { get; set; }

        [ForeignKey("Customer")]
        [Required(ErrorMessage = "Customer id is required.")]
        public int CustomerId { get; set; }
        public Customer? Customer { get; set; }

        [ForeignKey("LoanType")]
        [Required(ErrorMessage = "Loan type is required.")]
        public int LoanTypeId { get; set; }
        public LoanType? LoanType { get; set; }

        [Required(ErrorMessage = "Enter the loan amount.")]
        [Range(1, 999999999, ErrorMessage = "Loan amount must be greater than 0.")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal RequestedAmount { get; set; }

        [Required(ErrorMessage = "Tenure month is required.")]
        public int TenureMonths { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? ApprovedAmount { get; set; }

        [Required]
        public string CurrentStatus { get; set; } = "Pending";

        public DealReviews? DealReviews { get; set; }
        public SanctionLetter? SanctionLetter { get; set; }
        public Disbursement? Disbursement { get; set; }
    }
}