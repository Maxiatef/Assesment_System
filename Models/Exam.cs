using System.ComponentModel.DataAnnotations;

namespace Assesment.Models
{
    public class Exam
    {
        public int Id { get; set; }

        [Required]
        public required string Title { get; set; }

        public string? Description { get; set; }

        [Required]
        public required string FilePath { get; set; } // Path to the Word document

        public int CreatedByUserId { get; set; }
        public User? CreatedBy { get; set; } // Navigation property

        public ExamStatus Status { get; set; } = ExamStatus.Pending;

        public int? ApprovedByUserId { get; set; }
        public User? ApprovedBy { get; set; } // Navigation property

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public DateTime? ApprovedDate { get; set; }
    }

    public enum ExamStatus
    {
        Pending,
        Approved,
        Rejected
    }
}